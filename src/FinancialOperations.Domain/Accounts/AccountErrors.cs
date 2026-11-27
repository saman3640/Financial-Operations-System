using FinancialOperations.Domain.Common;

namespace FinancialOperations.Domain.Accounts;

public static class AccountErrors
{
    public static readonly Error EmptyCustomerId = Error.Validation(
        "Account.EmptyCustomerId",
        "Account must belong to a customer.");

    public static readonly Error NotActive = Error.Conflict(
        "Account.NotActive",
        "Account is not active and cannot be used for this operation.");

    public static readonly Error AlreadyActive = Error.Conflict(
        "Account.AlreadyActive",
        "Account is already active.");

    public static readonly Error AlreadyFrozen = Error.Conflict(
        "Account.AlreadyFrozen",
        "Account is already frozen.");

    /// <summary>بستن حساب فقط با موجودی صفر مجاز است؛ خطای «موجودی ناکافی» این وضعیت را توضیح نمی‌داد.</summary>
    public static readonly Error CloseRequiresZeroBalance = Error.Conflict(
        "Account.CloseRequiresZeroBalance",
        "An account can only be closed when its balance is zero.");

    public static readonly Error AlreadyClosed = Error.Conflict(
        "Account.AlreadyClosed",
        "Account is already closed.");

    public static readonly Error Closed = Error.Conflict(
        "Account.Closed",
        "A closed account cannot be used for this operation.");

    public static readonly Error AmountMustBePositive = Error.Validation(
        "Account.AmountMustBePositive",
        "Amount must be greater than zero.");

    public static readonly Error ReasonRequired = Error.Validation(
        "Account.ReasonRequired",
        "A reason is required for this operation.");

    public static readonly Error InsufficientFunds = Error.Validation(
        "Account.InsufficientFunds",
        "Available balance is not sufficient for this operation.");

    public static Error CurrencyMismatch(Currency accountCurrency, Currency amountCurrency) => Error.Validation(
        "Account.CurrencyMismatch",
        $"Account currency '{accountCurrency}' does not match amount currency '{amountCurrency}'.");

    public static Error ReasonTooLong(int maxLength) => Error.Validation(
        "Account.ReasonTooLong",
        $"Reason cannot be longer than {maxLength} characters.");
}
