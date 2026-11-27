using FinancialOperations.Domain.Common;

namespace FinancialOperations.UnitTests.Domain;

public sealed class MoneyTests
{
    [Fact]
    public void Create_WithValidAmount_KeepsAmountAndCurrency()
    {
        var result = Money.Create(1_250_000.5m, Currency.Irr);

        Assert.True(result.IsSuccess);
        Assert.Equal(1_250_000.5m, result.Value.Amount);
        Assert.Equal(Currency.Irr, result.Value.Currency);
    }

    [Fact]
    public void Create_WithNegativeAmount_Fails()
    {
        var result = Money.Create(-1m, Currency.Irr);

        Assert.True(result.IsFailure);
        Assert.Equal("Money.NegativeAmount", result.Error!.Code);
    }

    [Fact]
    public void Create_WithZeroAmount_Succeeds()
    {
        // مبلغ صفر برای «موجودی» معتبر است؛ فقط «انتقال» باید آن را رد کند.
        var result = Money.Create(0m, Currency.Irr);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value.IsZero);
    }

    [Fact]
    public void Create_WithMoreThanFourDecimals_FailsInsteadOfRounding()
    {
        var result = Money.Create(10.123456m, Currency.Irr);

        Assert.True(result.IsFailure);
        Assert.Equal("Money.TooManyDecimals", result.Error!.Code);
    }

    [Fact]
    public void Create_ExceedingDecimal19Scale4_Fails()
    {
        var result = Money.Create(1_000_000_000_000_000m, Currency.Irr);

        Assert.True(result.IsFailure);
        Assert.Equal("Money.AmountTooLarge", result.Error!.Code);
    }

    [Fact]
    public void Create_WithUndefinedCurrency_Fails()
    {
        var result = Money.Create(10m, (Currency)99);

        Assert.True(result.IsFailure);
        Assert.Equal("Money.UnsupportedCurrency", result.Error!.Code);
    }

    [Fact]
    public void Add_WithSameCurrency_ReturnsSum()
    {
        var sum = TestData.Irr(100.25m).Add(TestData.Irr(24.75m));

        Assert.True(sum.IsSuccess);
        Assert.Equal(125m, sum.Value.Amount);
    }

    [Fact]
    public void Add_WithDifferentCurrency_Fails()
    {
        var sum = TestData.Irr(100m).Add(TestData.Usd(100m));

        Assert.True(sum.IsFailure);
        Assert.Equal("Money.DifferentCurrency", sum.Error!.Code);
    }

    [Fact]
    public void Subtract_MoreThanAmount_Fails()
    {
        var difference = TestData.Irr(100m).Subtract(TestData.Irr(100.01m));

        Assert.True(difference.IsFailure);
        Assert.Equal("Money.InsufficientAmount", difference.Error!.Code);
    }

    [Fact]
    public void Subtract_SameCurrency_ReturnsDifference()
    {
        var difference = TestData.Irr(100m).Subtract(TestData.Irr(40m));

        Assert.True(difference.IsSuccess);
        Assert.Equal(60m, difference.Value.Amount);
    }

    [Fact]
    public void Zero_HasMatchingCurrencyAndZeroAmount()
    {
        var zero = Money.Zero(Currency.Usd);

        Assert.True(zero.IsZero);
        Assert.Equal(Currency.Usd, zero.Currency);
    }
}
