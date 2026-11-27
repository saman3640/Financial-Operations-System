using FinancialOperations.Domain.Common;

namespace FinancialOperations.Domain.Transfers;

/// <summary>
/// سطر دفتر (ledger entry) یک طرف انتقال: تغییرناپذیر پس از ثبت.
/// <para>
/// موجودی پس از عملیات (<see cref="BalanceAfter"/>) نگه داشته می‌شود تا بتوان درستی دفتر را
/// بازسازی و بررسی کرد: <c>Σ credits − Σ debits = balance</c>.
/// اصلاح سطر ثبت‌شده ممنوع است؛ اصلاح فقط با انتقال جبرانی انجام می‌شود.
/// </para>
/// </summary>
public sealed class Transaction
{
    private Transaction(
        Guid id,
        Guid accountId,
        Guid transferId,
        LedgerDirection direction,
        Money amount,
        Money balanceAfter,
        DateTimeOffset occurredAt)
    {
        Id = id;
        AccountId = accountId;
        TransferId = transferId;
        Direction = direction;
        Amount = amount;
        BalanceAfter = balanceAfter;
        OccurredAt = occurredAt;
    }

    private Transaction()
    {
        // برای ORM در فاز ۳.
        Amount = null!;
        BalanceAfter = null!;
    }

    public Guid Id { get; private set; }

    public Guid AccountId { get; private set; }

    public Guid TransferId { get; private set; }

    public LedgerDirection Direction { get; private set; }

    public Money Amount { get; private set; }

    public Money BalanceAfter { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    /// <summary>فقط Aggregate والد (<see cref="Transfer"/>) سطر دفتر می‌سازد.</summary>
    internal static Transaction Create(
        Guid transferId,
        Guid accountId,
        LedgerDirection direction,
        Money amount,
        Money balanceAfter,
        DateTimeOffset occurredAt) =>
        new(Guid.NewGuid(), accountId, transferId, direction, amount, balanceAfter, occurredAt);
}
