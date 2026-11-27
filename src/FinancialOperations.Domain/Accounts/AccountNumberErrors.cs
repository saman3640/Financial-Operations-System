using FinancialOperations.Domain.Common;

namespace FinancialOperations.Domain.Accounts;

public static class AccountNumberErrors
{
    public static readonly Error Required = Error.Validation(
        "AccountNumber.Required",
        "Account number is required.");

    public static readonly Error InvalidLength = Error.Validation(
        "AccountNumber.InvalidLength",
        $"Account number must be exactly {AccountNumber.TotalLength} characters long.");

    public static readonly Error InvalidPrefix = Error.Validation(
        "AccountNumber.InvalidPrefix",
        $"Account number must start with '{AccountNumber.Prefix}'.");

    public static readonly Error InvalidCharacters = Error.Validation(
        "AccountNumber.InvalidCharacters",
        "Account number must contain digits after the prefix.");
}
