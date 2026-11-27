using FinancialOperations.Domain.Common;

namespace FinancialOperations.Domain.Customers;

public static class PersonNameErrors
{
    public static readonly Error FirstNameRequired = Error.Validation(
        "PersonName.FirstNameRequired",
        "First name is required.");

    public static readonly Error LastNameRequired = Error.Validation(
        "PersonName.LastNameRequired",
        "Last name is required.");

    public static Error TooLong(string part, int maxLength) => Error.Validation(
        "PersonName.TooLong",
        $"{part} cannot be longer than {maxLength} characters.");
}
