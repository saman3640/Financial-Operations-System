using FinancialOperations.Domain.Common;

namespace FinancialOperations.Domain.Accounts;

/// <summary>
/// Aggregate Root حساب: موجودی و وضعیت، و تنها راه تغییر موجودی (<see cref="Debit"/> / <see cref="Credit"/>).
/// <para>
/// هیچ setter عمومی روی <see cref="Balance"/> وجود ندارد؛ اگر لایه‌ی بالاتر می‌توانست
/// <c>account.Balance -= amount</c> بنویسد، Invariant «موجودی کافی» قابل دور زدن بود.
/// </para>
/// </summary>
public sealed class Account
{
    public const int MaxReasonLength = 500;

    private Account(Guid id, Guid customerId, AccountNumber number, Currency currency, DateTimeOffset openedAt)
    {
        Id = id;
        CustomerId = customerId;
        Number = number;
        Currency = currency;
        Balance = Money.Zero(currency);
        AvailableBalance = Money.Zero(currency);
        Status = AccountStatus.Active;
        OpenedAt = openedAt;
    }

    private Account()
    {
        // برای ORM در فاز ۳.
        Number = null!;
        Balance = null!;
        AvailableBalance = null!;
    }

    public Guid Id { get; private set; }

    /// <summary>ارجاع به Aggregate مشتری فقط با شناسه (نه شیء درون‌حافظه).</summary>
    public Guid CustomerId { get; private set; }

    public AccountNumber Number { get; private set; }

    public Currency Currency { get; private set; }

    public Money Balance { get; private set; }

    /// <summary>
    /// موجودی قابل استفاده. امروز برابر <see cref="Balance"/> است؛ در فاز Hold
    /// (رزرو مبلغ) این دو از هم جدا می‌شوند بدون تغییر امضای عملیات.
    /// </summary>
    public Money AvailableBalance { get; private set; }

    public AccountStatus Status { get; private set; }

    public DateTimeOffset OpenedAt { get; private set; }

    public bool IsActive => Status == AccountStatus.Active;

    public static Result<Account> Open(Guid customerId, AccountNumber number, Currency currency, DateTimeOffset openedAt)
    {
        ArgumentNullException.ThrowIfNull(number);

        if (customerId == Guid.Empty)
        {
            return AccountErrors.EmptyCustomerId;
        }

        if (!Enum.IsDefined(currency))
        {
            return MoneyErrors.UnsupportedCurrency(currency.ToString());
        }

        return Result.Success(new Account(Guid.NewGuid(), customerId, number, currency, openedAt));
    }

    /// <summary>کاهش موجودی مبدأ انتقال. Invariant «موجودی کافی» فقط همین‌جا اجرا می‌شود.</summary>
    public Result Debit(Money amount)
    {
        ArgumentNullException.ThrowIfNull(amount);

        var validationError = ValidateOperation(amount);
        if (validationError is not null)
        {
            return validationError;
        }

        if (amount.IsGreaterThan(AvailableBalance))
        {
            return AccountErrors.InsufficientFunds;
        }

        // Invariant بالا تضمین می‌کند تفریق منفی نمی‌شود.
        Balance = Balance.Subtract(amount).Value;
        AvailableBalance = AvailableBalance.Subtract(amount).Value;
        return Result.Success();
    }

    /// <summary>افزایش موجودی مقصد انتقال.</summary>
    public Result Credit(Money amount)
    {
        ArgumentNullException.ThrowIfNull(amount);

        var validationError = ValidateOperation(amount);
        if (validationError is not null)
        {
            return validationError;
        }

        Balance = Balance.Add(amount).Value;
        AvailableBalance = AvailableBalance.Add(amount).Value;
        return Result.Success();
    }

    public Result Freeze(string reason)
    {
        if (Status == AccountStatus.Closed)
        {
            return AccountErrors.Closed;
        }

        if (Status == AccountStatus.Frozen)
        {
            return AccountErrors.AlreadyFrozen;
        }

        var reasonError = ValidateReason(reason);
        if (reasonError is not null)
        {
            return reasonError;
        }

        Status = AccountStatus.Frozen;
        return Result.Success();
    }

    public Result Activate()
    {
        if (Status == AccountStatus.Closed)
        {
            return AccountErrors.Closed;
        }

        if (Status == AccountStatus.Active)
        {
            return AccountErrors.AlreadyActive;
        }

        Status = AccountStatus.Active;
        return Result.Success();
    }

    /// <summary>بستن حساب فقط با موجودی صفر مجاز است تا پول «گم» نشود.</summary>
    public Result Close()
    {
        if (Status == AccountStatus.Closed)
        {
            return AccountErrors.AlreadyClosed;
        }

        if (!Balance.IsZero)
        {
            return AccountErrors.CloseRequiresZeroBalance;
        }

        Status = AccountStatus.Closed;
        return Result.Success();
    }

    private Error? ValidateOperation(Money amount)
    {
        if (Status == AccountStatus.Closed)
        {
            return AccountErrors.Closed;
        }

        if (Status != AccountStatus.Active)
        {
            return AccountErrors.NotActive;
        }

        if (amount.Currency != Currency)
        {
            return AccountErrors.CurrencyMismatch(Currency, amount.Currency);
        }

        return amount.IsZero ? AccountErrors.AmountMustBePositive : null;
    }

    private static Error? ValidateReason(string? reason)
    {
        var normalized = reason?.Trim();
        if (string.IsNullOrEmpty(normalized))
        {
            return AccountErrors.ReasonRequired;
        }

        return normalized.Length > MaxReasonLength
            ? AccountErrors.ReasonTooLong(MaxReasonLength)
            : null;
    }
}
