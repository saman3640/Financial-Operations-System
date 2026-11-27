using FinancialOperations.Domain.Common;

namespace FinancialOperations.Domain.Customers;

public static class EmailErrors
{
    public static readonly Error Required = Error.Validation(
        "Email.Required",
        "Email is required.");

    public static readonly Error InvalidFormat = Error.Validation(
        "Email.InvalidFormat",
        "Email format is not valid.");

    public static Error TooLong(int maxLength) => Error.Validation(
        "Email.TooLong",
        $"Email cannot be longer than {maxLength} characters.");
}
