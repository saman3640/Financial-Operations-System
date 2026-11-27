namespace FinancialOperations.Domain.Common;

public static class MoneyErrors
{
    public static readonly Error NegativeAmount = Error.Validation(
        "Money.NegativeAmount",
        "Amount cannot be negative.");

    public static readonly Error TooManyDecimals = Error.Validation(
        "Money.TooManyDecimals",
        $"Amount cannot have more than {Money.MaxScale} decimal places.");

    public static readonly Error AmountTooLarge = Error.Validation(
        "Money.AmountTooLarge",
        $"Amount cannot exceed {Money.MaxAmount}.");

    public static readonly Error DifferentCurrency = Error.Validation(
        "Money.DifferentCurrency",
        "Both amounts must use the same currency.");

    public static readonly Error InsufficientAmount = Error.Validation(
        "Money.InsufficientAmount",
        "The subtracted amount is greater than the amount itself.");

    public static Error UnsupportedCurrency(string? currency) => Error.Validation(
        "Money.UnsupportedCurrency",
        $"Currency '{currency}' is not supported.");
}
