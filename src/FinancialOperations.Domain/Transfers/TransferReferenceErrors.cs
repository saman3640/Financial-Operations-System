using FinancialOperations.Domain.Common;

namespace FinancialOperations.Domain.Transfers;

public static class TransferReferenceErrors
{
    public static readonly Error Required = Error.Validation(
        "TransferReference.Required",
        "Transfer reference is required.");

    public static readonly Error InvalidCharacters = Error.Validation(
        "TransferReference.InvalidCharacters",
        "Transfer reference may only contain letters, digits, '-', '_' and '/'.");

    public static Error TooLong(int maxLength) => Error.Validation(
        "TransferReference.TooLong",
        $"Transfer reference cannot be longer than {maxLength} characters.");
}
