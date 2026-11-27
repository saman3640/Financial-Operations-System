using FinancialOperations.Domain.Common;

namespace FinancialOperations.Domain.Accounts;

/// <summary>
/// شماره حساب شبیه‌سازی‌شده: پیشوند <c>IR</c> + ۲۲ رقم (الگوی شماره شبا) = ۲۴ کاراکتر.
/// <para>
/// VO است تا قالب در یک نقطه کنترل شود؛ رشته‌ی خام در همه‌ی لایه‌ها می‌توانست هر مقداری بگیرد.
/// </para>
/// </summary>
public sealed record AccountNumber
{
    public const string Prefix = "IR";
    public const int DigitsLength = 22;
    public const int TotalLength = 24; // "IR" + 22 رقم

    private AccountNumber(string value) => Value = value;

    public string Value { get; }

    public static Result<AccountNumber> Create(string? value)
    {
        var normalized = value?.Trim().Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();

        if (string.IsNullOrEmpty(normalized))
        {
            return AccountNumberErrors.Required;
        }

        if (normalized.Length != TotalLength)
        {
            return AccountNumberErrors.InvalidLength;
        }

        if (!normalized.StartsWith(Prefix, StringComparison.Ordinal))
        {
            return AccountNumberErrors.InvalidPrefix;
        }

        if (!normalized.AsSpan(Prefix.Length).ContainsAnyExceptInRange('0', '9'))
        {
            return Result.Success(new AccountNumber(normalized));
        }

        return AccountNumberErrors.InvalidCharacters;
    }

    public override string ToString() => Value;
}
