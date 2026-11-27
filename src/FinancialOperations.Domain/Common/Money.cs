namespace FinancialOperations.Domain.Common;

/// <summary>
/// Value Object پول: مقدار + ارز، بر پایه‌ی <see cref="decimal"/>.
/// <para>
/// قواعد:
/// </para>
/// <list type="bullet">
/// <item>مبلغ منفی مجاز نیست (موجودی و مبلغ انتقال هر دو نامنفی‌اند).</item>
/// <item>حداکثر ۴ رقم اعشار، هم‌خوان با <c>decimal(19,4)</c> در SQL Server؛ گردکردن خودکار انجام نمی‌شود بلکه ورودی نامعتبر رد می‌شود.</item>
/// <item>هر عملیات حسابی فقط با ارز یکسان مجاز است.</item>
/// </list>
/// <para>
/// تغییرناپذیر است: هر تغییر، نمونه‌ی جدیدی برمی‌گرداند.
/// </para>
/// </summary>
public sealed record Money
{
    /// <summary>تعداد ارقام اعشار (متناظر با <c>decimal(19,4)</c>).</summary>
    public const int MaxScale = 4;

    /// <summary>بزرگ‌ترین مقدار قابل ذخیره در <c>decimal(19,4)</c>.</summary>
    public const decimal MaxAmount = 999_999_999_999_999.9999m;

    private Money(decimal amount, Currency currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public decimal Amount { get; }

    public Currency Currency { get; }

    public bool IsZero => Amount == 0m;

    /// <summary>ساخت پول با اعتبارسنجی. نقطه‌ی واحد کنترل دقت و علامت.</summary>
    public static Result<Money> Create(decimal amount, Currency currency)
    {
        if (!Enum.IsDefined(currency))
        {
            return MoneyErrors.UnsupportedCurrency(currency.ToString());
        }

        if (amount < 0m)
        {
            return MoneyErrors.NegativeAmount;
        }

        if (decimal.Round(amount, MaxScale) != amount)
        {
            return MoneyErrors.TooManyDecimals;
        }

        if (amount > MaxAmount)
        {
            return MoneyErrors.AmountTooLarge;
        }

        return Result.Success(new Money(amount, currency));
    }

    /// <summary>مبلغ صفر در ارز مشخص (ابتدای موجودی حساب).</summary>
    public static Money Zero(Currency currency) => new(0m, currency);

    public bool HasSameCurrencyAs(Money other) => Currency == other.Currency;

    public Result<Money> Add(Money other)
    {
        if (!HasSameCurrencyAs(other))
        {
            return MoneyErrors.DifferentCurrency;
        }

        return Create(Amount + other.Amount, Currency);
    }

    public Result<Money> Subtract(Money other)
    {
        if (!HasSameCurrencyAs(other))
        {
            return MoneyErrors.DifferentCurrency;
        }

        if (other.Amount > Amount)
        {
            return MoneyErrors.InsufficientAmount;
        }

        return Create(Amount - other.Amount, Currency);
    }

    /// <summary>مقایسه‌ی مقدار؛ فقط برای ارز یکسان معنا دارد.</summary>
    public bool IsGreaterThan(Money other) => Amount.CompareTo(other.Amount) > 0;

    public override string ToString() => $"{Amount:0.####} {Currency}";
}
