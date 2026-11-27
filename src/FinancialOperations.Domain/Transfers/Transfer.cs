using FinancialOperations.Domain.Common;

namespace FinancialOperations.Domain.Transfers;

/// <summary>
/// Aggregate Root انتقال: «قصد جابه‌جایی پول» با چرخه‌ی عمر و دو سطر دفتر در درون مرز خود.
/// <para>
/// این Aggregate دو <c>Account</c> را تغییر نمی‌دهد (هر حساب Aggregate مستقل خودش است)؛
/// هماهنگی برداشت/واریز در یک تراکنش، کار Use Case لایه‌ی Application است.
/// دامنه در این کلاس تضمین می‌کند که سطرهای دفتر فقط برای یک انتقال کامل‌شده و
/// هم‌ارز با مبلغ انتقال ساخته شوند.
/// </para>
/// </summary>
public sealed class Transfer
{
    public const int MaxIdempotencyKeyLength = 100;
    public const int MaxReasonLength = 500;

    private readonly List<Transaction> _ledgerEntries = [];

    private Transfer(
        Guid id,
        Guid sourceAccountId,
        Guid destinationAccountId,
        Money amount,
        TransferReference reference,
        string idempotencyKey,
        DateTimeOffset requestedAt,
        Guid? reversalOfTransferId)
    {
        Id = id;
        SourceAccountId = sourceAccountId;
        DestinationAccountId = destinationAccountId;
        Amount = amount;
        Reference = reference;
        IdempotencyKey = idempotencyKey;
        RequestedAt = requestedAt;
        ReversalOfTransferId = reversalOfTransferId;
        Status = TransferStatus.Pending;
    }

    private Transfer()
    {
        // برای ORM در فاز ۳.
        Amount = null!;
        Reference = null!;
        IdempotencyKey = string.Empty;
    }

    public Guid Id { get; private set; }

    public Guid SourceAccountId { get; private set; }

    public Guid DestinationAccountId { get; private set; }

    public Money Amount { get; private set; }

    public TransferStatus Status { get; private set; }

    public TransferReference Reference { get; private set; }

    /// <summary>کلید idempotency درخواست؛ ایندکس یکتا روی آن در فاز ۳ ساخته می‌شود.</summary>
    public string IdempotencyKey { get; private set; }

    /// <summary>اگر این انتقال، برگشت یک انتقال دیگر باشد، شناسه‌ی انتقال اصلی.</summary>
    public Guid? ReversalOfTransferId { get; private set; }

    /// <summary>
    /// شناسه‌ی انتقال جبرانی که این انتقال را برگشت داده است.
    /// <para>
    /// بدون نگه‌داشتن این شناسه، فراخوان مجبور بود ارتباط برگشت را جای دیگری نگه دارد؛
    /// اکنون واقعیت «چه چیزی این انتقال را برگشت داد» داخل خود Aggregate ثبت می‌شود.
    /// </para>
    /// </summary>
    public Guid? ReversedByTransferId { get; private set; }

    public DateTimeOffset RequestedAt { get; private set; }

    public DateTimeOffset? CompletedAt { get; private set; }

    public DateTimeOffset? FailedAt { get; private set; }

    public string? FailureReason { get; private set; }

    public IReadOnlyList<Transaction> LedgerEntries => _ledgerEntries;

    /// <summary>
    /// ساخت «قصد انتقال» با اعتبارسنجی همه‌ی Invariantهای مستقل از پایگاه‌داده:
    /// مبلغ > ۰، مبدأ ≠ مقصد، مبدأ/مقصد غیرخالی، کلید idempotency معتبر.
    /// </summary>
    public static Result<Transfer> Create(
        Guid sourceAccountId,
        Guid destinationAccountId,
        Money amount,
        TransferReference reference,
        string? idempotencyKey,
        DateTimeOffset requestedAt,
        Guid? reversalOfTransferId = null)
    {
        ArgumentNullException.ThrowIfNull(amount);
        ArgumentNullException.ThrowIfNull(reference);

        if (sourceAccountId == Guid.Empty)
        {
            return TransferErrors.SourceAccountRequired;
        }

        if (destinationAccountId == Guid.Empty)
        {
            return TransferErrors.DestinationAccountRequired;
        }

        if (sourceAccountId == destinationAccountId)
        {
            return TransferErrors.SameAccount;
        }

        if (amount.IsZero)
        {
            return TransferErrors.AmountMustBePositive;
        }

        var normalizedKey = idempotencyKey?.Trim();
        if (string.IsNullOrEmpty(normalizedKey))
        {
            return TransferErrors.IdempotencyKeyRequired;
        }

        if (normalizedKey.Length > MaxIdempotencyKeyLength)
        {
            return TransferErrors.IdempotencyKeyTooLong(MaxIdempotencyKeyLength);
        }

        return Result.Success(new Transfer(
            Guid.NewGuid(),
            sourceAccountId,
            destinationAccountId,
            amount,
            reference,
            normalizedKey,
            requestedAt,
            reversalOfTransferId));
    }

    /// <summary>
    /// تکمیل انتقال و ثبت دو سطر دفتر (بدهکار مبدأ، بستانکار مقصد).
    /// <para>
    /// موجودی پس از عملیات را لایه‌ی Application (که دو حساب را تغییر داده) پاس می‌دهد؛
    /// دامنه صحت ارز و هم‌ارزی مبلغ سطرها با مبلغ انتقال را بررسی می‌کند.
    /// </para>
    /// </summary>
    public Result Complete(Money sourceBalanceAfter, Money destinationBalanceAfter, DateTimeOffset completedAt)
    {
        ArgumentNullException.ThrowIfNull(sourceBalanceAfter);
        ArgumentNullException.ThrowIfNull(destinationBalanceAfter);

        if (Status != TransferStatus.Pending)
        {
            return TransferErrors.NotPending;
        }

        if (_ledgerEntries.Count > 0)
        {
            return TransferErrors.AlreadyHasLedgerEntries;
        }

        if (sourceBalanceAfter.Currency != Amount.Currency)
        {
            return TransferErrors.BalanceCurrencyMismatch(Amount.Currency, sourceBalanceAfter.Currency);
        }

        if (destinationBalanceAfter.Currency != Amount.Currency)
        {
            return TransferErrors.BalanceCurrencyMismatch(Amount.Currency, destinationBalanceAfter.Currency);
        }

        _ledgerEntries.Add(Transaction.Create(
            Id,
            SourceAccountId,
            LedgerDirection.Debit,
            Amount,
            sourceBalanceAfter,
            completedAt));

        _ledgerEntries.Add(Transaction.Create(
            Id,
            DestinationAccountId,
            LedgerDirection.Credit,
            Amount,
            destinationBalanceAfter,
            completedAt));

        Status = TransferStatus.Completed;
        CompletedAt = completedAt;
        return Result.Success();
    }

    /// <summary>ثبت شکست انتقال پیش از تکمیل (مثلاً حساب مبدأ غیرفعال شد).</summary>
    public Result Fail(string reason, DateTimeOffset failedAt)
    {
        if (Status != TransferStatus.Pending)
        {
            return TransferErrors.NotPending;
        }

        var normalized = reason?.Trim();
        if (string.IsNullOrEmpty(normalized))
        {
            return TransferErrors.ReasonRequired;
        }

        if (normalized.Length > MaxReasonLength)
        {
            return TransferErrors.ReasonTooLong(MaxReasonLength);
        }

        Status = TransferStatus.Failed;
        FailedAt = failedAt;
        FailureReason = normalized;
        return Result.Success();
    }

    /// <summary>
    /// علامت‌گذاری انتقال به‌عنوان برگشت‌خورده با یک انتقال جبرانی جدید.
    /// تاریخچه ویرایش نمی‌شود؛ واقعیت جدید اضافه می‌شود.
    /// </summary>
    /// <param name="compensatingTransferId">شناسه‌ی انتقال جبرانی؛ در <see cref="ReversedByTransferId"/> ثبت می‌شود.</param>
    public Result MarkReversed(Guid compensatingTransferId)
    {
        if (Status != TransferStatus.Completed)
        {
            return TransferErrors.NotCompleted;
        }

        if (compensatingTransferId == Guid.Empty)
        {
            return TransferErrors.ReversalTransferIdRequired;
        }

        if (compensatingTransferId == Id)
        {
            return TransferErrors.ReversalTransferIdRequired;
        }

        Status = TransferStatus.Reversed;
        ReversedByTransferId = compensatingTransferId;
        return Result.Success();
    }
}
