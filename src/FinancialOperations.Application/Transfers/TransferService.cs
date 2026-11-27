using FinancialOperations.Application.Abstractions;
using FinancialOperations.Application.Common;
using FinancialOperations.Domain.Common;
using FinancialOperations.Domain.Transfers;

namespace FinancialOperations.Application.Transfers;

/// <summary>
/// Use Case انتقال وجه: هماهنگ‌کردن دو Aggregate حساب و یک Aggregate انتقال.
/// <para>
/// ترتیب کار: idempotency → بارگذاری حساب‌ها → ساخت مبلغ → برداشت از مبدأ → واریز به مقصد →
/// تکمیل انتقال و ثبت سطرهای دفتر. اگر مرحله‌ای شکست بخورد، اثر مراحل قبلی برگشت داده می‌شود.
/// در فاز ۳ همین توالی داخل یک تراکنش پایگاه‌داده و با قفل/هم‌زمانی اجرا می‌شود.
/// </para>
/// </summary>
public sealed class TransferService(
    IAccountRepository accounts,
    ITransferRepository transfers,
    IClock clock)
{
    public async Task<Result<Transfer>> CreateAsync(
        Guid sourceAccountId,
        Guid destinationAccountId,
        decimal amount,
        string? idempotencyKey,
        Guid? reversalOfTransferId,
        CancellationToken cancellationToken)
    {
        var normalizedKey = idempotencyKey?.Trim();
        if (!string.IsNullOrEmpty(normalizedKey))
        {
            var replay = await transfers.FindByIdempotencyKeyAsync(normalizedKey, cancellationToken);
            if (replay is not null)
            {
                // همان درخواست قبلی است؛ دوباره پول جابه‌جا نمی‌شود.
                return Result.Success(replay);
            }
        }

        var source = await accounts.FindAsync(sourceAccountId, cancellationToken);
        if (source is null)
        {
            return ApplicationErrors.AccountNotFound;
        }

        var destination = await accounts.FindAsync(destinationAccountId, cancellationToken);
        if (destination is null)
        {
            return ApplicationErrors.AccountNotFound;
        }

        var money = Money.Create(amount, source.Currency);
        if (money.IsFailure)
        {
            return money.Error!;
        }

        if (destination.Currency != source.Currency)
        {
            return TransferErrors.BalanceCurrencyMismatch(source.Currency, destination.Currency);
        }

        var reference = TransferReference.Create($"TRF-{clock.UtcNow:yyyy}-{Guid.NewGuid():N}"[..17].ToUpperInvariant());
        if (reference.IsFailure)
        {
            return reference.Error!;
        }

        var transfer = Transfer.Create(
            sourceAccountId,
            destinationAccountId,
            money.Value,
            reference.Value,
            normalizedKey,
            clock.UtcNow,
            reversalOfTransferId);

        if (transfer.IsFailure)
        {
            return transfer.Error!;
        }

        var debit = source.Debit(money.Value);
        if (debit.IsFailure)
        {
            // انتقال ثبت نشد؛ چیزی برای برگشت نیست.
            return debit.Error!;
        }

        var credit = destination.Credit(money.Value);
        if (credit.IsFailure)
        {
            // جبران: پول از مبدأ کم شده ولی به مقصد نرسیده است.
            source.Credit(money.Value);
            return credit.Error!;
        }

        var completed = transfer.Value.Complete(source.Balance, destination.Balance, clock.UtcNow);
        if (completed.IsFailure)
        {
            destination.Debit(money.Value);
            source.Credit(money.Value);
            return completed.Error!;
        }

        transfers.Add(transfer.Value);
        return transfer;
    }

    public async Task<Result<Transfer>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var transfer = await transfers.FindAsync(id, cancellationToken);
        if (transfer is null)
        {
            return ApplicationErrors.TransferNotFound;
        }

        return Result.Success(transfer);
    }

    public Task<IReadOnlyList<Transfer>> ListAsync(CancellationToken cancellationToken) =>
        transfers.ListAsync(cancellationToken);
}
