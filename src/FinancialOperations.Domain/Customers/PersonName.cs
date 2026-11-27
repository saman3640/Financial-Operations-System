using FinancialOperations.Domain.Common;

namespace FinancialOperations.Domain.Customers;

/// <summary>
/// نام شخص به‌عنوان Value Object: یک نقطه‌ی اعتبارسنجی و نرمال‌سازی (trim) برای همه‌ی لایه‌ها.
/// </summary>
public sealed record PersonName
{
    public const int MaxLength = 100;

    private PersonName(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    public string FirstName { get; }

    public string LastName { get; }

    public string FullName => $"{FirstName} {LastName}";

    public static Result<PersonName> Create(string? firstName, string? lastName)
    {
        var normalizedFirstName = firstName?.Trim();
        if (string.IsNullOrEmpty(normalizedFirstName))
        {
            return PersonNameErrors.FirstNameRequired;
        }

        if (normalizedFirstName.Length > MaxLength)
        {
            return PersonNameErrors.TooLong("First name", MaxLength);
        }

        var normalizedLastName = lastName?.Trim();
        if (string.IsNullOrEmpty(normalizedLastName))
        {
            return PersonNameErrors.LastNameRequired;
        }

        if (normalizedLastName.Length > MaxLength)
        {
            return PersonNameErrors.TooLong("Last name", MaxLength);
        }

        return Result.Success(new PersonName(normalizedFirstName, normalizedLastName));
    }

    public override string ToString() => FullName;
}
