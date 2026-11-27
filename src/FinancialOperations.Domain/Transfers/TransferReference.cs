using FinancialOperations.Domain.Common;

namespace FinancialOperations.Domain.Transfers;

/// <summary>
/// شناسه‌ی خوانا و قابل ارجاع برای انتقال (مثل <c>TRF-2026-000123</c>).
/// <para>
/// چرا VO؟ پشتیبانی مشتری باید بتواند با یک کد خوانا صحبت کند، بدون افشای
/// <c>Guid</c> داخلی؛ و قالب این کد باید در یک نقطه‌ی واحد کنترل شود.
/// </para>
/// </summary>
public sealed record TransferReference
{
    public const int MaxLength = 32;

    private TransferReference(string value) => Value = value;

    public string Value { get; }

    public static Result<TransferReference> Create(string? value)
    {
        var normalized = value?.Trim().ToUpperInvariant();

        if (string.IsNullOrEmpty(normalized))
        {
            return TransferReferenceErrors.Required;
        }

        if (normalized.Length > MaxLength)
        {
            return TransferReferenceErrors.TooLong(MaxLength);
        }

        if (!normalized.All(IsAllowedCharacter))
        {
            return TransferReferenceErrors.InvalidCharacters;
        }

        return Result.Success(new TransferReference(normalized));
    }

    private static bool IsAllowedCharacter(char character) =>
        char.IsAsciiLetterOrDigit(character)
        || character == '-'
        || character == '_'
        || character == '/';

    public override string ToString() => Value;
}
