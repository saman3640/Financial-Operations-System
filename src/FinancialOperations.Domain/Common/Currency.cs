namespace FinancialOperations.Domain.Common;

/// <summary>
/// ارزهای پشتیبانی‌شده. مجموعه بسته است تا مقدار نامعتبر به دامنه وارد نشود.
/// <para>
/// در این دامنه فقط انتقال با ارز یکسان مجاز است (فرض A1)؛ تبدیل ارز خارج از مرز دامنه است.
/// ارز پیش‌فرض پروژه <see cref="Irr"/> است.
/// </para>
/// </summary>
public enum Currency
{
    /// <summary>ریال ایران (ارز پیش‌فرض دامنه، بدون اعشار در واقعیت ولی با دقت ۴ رقم ذخیره می‌شود).</summary>
    Irr = 1,

    /// <summary>دلار آمریکا.</summary>
    Usd = 2,

    /// <summary>یورو.</summary>
    Eur = 3
}
