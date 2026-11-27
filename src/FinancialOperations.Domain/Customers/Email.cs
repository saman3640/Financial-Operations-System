using System.Globalization;
using FinancialOperations.Domain.Common;

namespace FinancialOperations.Domain.Customers;

/// <summary>
/// ایمیل به‌عنوان Value Object: نرمال‌سازی (trim + lowercase) و اعتبارسنجی فرمت در یک نقطه.
/// <para>
/// نرمال‌سازی مهم است چون یکتایی ایمیل در پایگاه‌داده باید بدون حساسیت به حروف بررسی شود؛
/// در غیر این صورت <c>A@x.com</c> و <c>a@x.com</c> دو مشتری جدا می‌شوند.
/// </para>
/// </summary>
public sealed record Email
{
    public const int MaxLength = 254;

    private Email(string value) => Value = value;

    public string Value { get; }

    public static Result<Email> Create(string? value)
    {
        var normalized = value?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(normalized))
        {
            return EmailErrors.Required;
        }

        if (normalized.Length > MaxLength)
        {
            return EmailErrors.TooLong(MaxLength);
        }

        if (!IsValidFormat(normalized))
        {
            return EmailErrors.InvalidFormat;
        }

        return Result.Success(new Email(normalized));
    }

    /// <summary>اعتبارسنجی ساده و قابل توضیح: یک '@'، بخش محلی و دامنه‌ی غیرخالی با حداقل یک نقطه.</summary>
    private static bool IsValidFormat(string value)
    {
        if (value.Any(char.IsWhiteSpace))
        {
            return false;
        }

        var atIndex = value.IndexOf('@', StringComparison.Ordinal);
        if (atIndex <= 0 || atIndex != value.LastIndexOf('@') || atIndex == value.Length - 1)
        {
            return false;
        }

        var localPart = value[..atIndex];
        var domain = value[(atIndex + 1)..];

        return localPart.Length > 0
            && domain.Contains('.', StringComparison.Ordinal)
            && !domain.StartsWith('.')
            && !domain.EndsWith('.')
            && domain.Split('.').All(part => part.Length > 0);
    }

    public override string ToString() => Value.ToString(CultureInfo.InvariantCulture);
}
