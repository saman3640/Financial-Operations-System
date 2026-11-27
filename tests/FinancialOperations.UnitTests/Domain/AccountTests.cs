using FinancialOperations.Domain.Accounts;
using FinancialOperations.Domain.Common;

namespace FinancialOperations.UnitTests.Domain;

public sealed class AccountTests
{
    [Fact]
    public void Open_InitializesActiveAccountWithZeroBalance()
    {
        var account = TestData.OpenAccount();

        Assert.NotEqual(Guid.Empty, account.Id);
        Assert.Equal(AccountStatus.Active, account.Status);
        Assert.True(account.Balance.IsZero);
        Assert.True(account.AvailableBalance.IsZero);
        Assert.Equal(Currency.Irr, account.Balance.Currency);
    }

    [Fact]
    public void Open_WithoutCustomer_Fails()
    {
        var result = Account.Open(Guid.Empty, TestData.Number(), Currency.Irr, TestData.Now);

        Assert.True(result.IsFailure);
        Assert.Equal("Account.EmptyCustomerId", result.Error!.Code);
    }

    [Fact]
    public void Credit_IncreasesBalanceAndAvailableBalance()
    {
        var account = TestData.OpenAccount();

        var result = account.Credit(TestData.Irr(500m));

        Assert.True(result.IsSuccess);
        Assert.Equal(500m, account.Balance.Amount);
        Assert.Equal(500m, account.AvailableBalance.Amount);
    }

    [Fact]
    public void Debit_WithSufficientBalance_ReducesBothBalances()
    {
        var account = TestData.OpenAccount(500m);

        var result = account.Debit(TestData.Irr(120.5m));

        Assert.True(result.IsSuccess);
        Assert.Equal(379.5m, account.Balance.Amount);
        Assert.Equal(379.5m, account.AvailableBalance.Amount);
    }

    [Fact]
    public void Debit_MoreThanAvailable_FailsAndKeepsBalance()
    {
        var account = TestData.OpenAccount(100m);

        var result = account.Debit(TestData.Irr(100.01m));

        Assert.True(result.IsFailure);
        Assert.Equal("Account.InsufficientFunds", result.Error!.Code);
        Assert.Equal(100m, account.Balance.Amount);
    }

    [Fact]
    public void Debit_ExactlyAvailable_SucceedsAndLeavesZero()
    {
        var account = TestData.OpenAccount(100m);

        var result = account.Debit(TestData.Irr(100m));

        Assert.True(result.IsSuccess);
        Assert.True(account.Balance.IsZero);
    }

    [Fact]
    public void Debit_ZeroAmount_Fails()
    {
        var account = TestData.OpenAccount(100m);

        var result = account.Debit(Money.Zero(Currency.Irr));

        Assert.True(result.IsFailure);
        Assert.Equal("Account.AmountMustBePositive", result.Error!.Code);
    }

    [Fact]
    public void Debit_WithDifferentCurrency_Fails()
    {
        var account = TestData.OpenAccount(100m);

        var result = account.Debit(TestData.Usd(10m));

        Assert.True(result.IsFailure);
        Assert.Equal("Account.CurrencyMismatch", result.Error!.Code);
        Assert.Equal(100m, account.Balance.Amount);
    }

    [Fact]
    public void Credit_WithDifferentCurrency_Fails()
    {
        var account = TestData.OpenAccount(currency: Currency.Usd);

        var result = account.Credit(Currency.Irr == Currency.Usd ? TestData.Usd(1m) : TestData.Irr(1m));

        Assert.True(result.IsFailure);
        Assert.Equal("Account.CurrencyMismatch", result.Error!.Code);
    }

    [Fact]
    public void Freeze_ThenDebit_Fails()
    {
        var account = TestData.OpenAccount(100m);

        Assert.True(account.Freeze("suspicious activity").IsSuccess);
        var result = account.Debit(TestData.Irr(10m));

        Assert.True(result.IsFailure);
        Assert.Equal("Account.NotActive", result.Error!.Code);
        Assert.Equal(AccountStatus.Frozen, account.Status);
        Assert.Equal(100m, account.Balance.Amount);
    }

    [Fact]
    public void Freeze_WithoutReason_Fails()
    {
        var account = TestData.OpenAccount();

        var result = account.Freeze("   ");

        Assert.True(result.IsFailure);
        Assert.Equal("Account.ReasonRequired", result.Error!.Code);
        Assert.Equal(AccountStatus.Active, account.Status);
    }

    [Fact]
    public void Activate_AfterFreeze_AllowsOperationsAgain()
    {
        var account = TestData.OpenAccount(100m);
        account.Freeze("review");

        Assert.True(account.Activate().IsSuccess);
        Assert.True(account.Debit(TestData.Irr(40m)).IsSuccess);
        Assert.Equal(60m, account.Balance.Amount);
    }

    [Fact]
    public void Activate_WhenAlreadyActive_Fails()
    {
        var result = TestData.OpenAccount().Activate();

        Assert.True(result.IsFailure);
        Assert.Equal("Account.AlreadyActive", result.Error!.Code);
    }

    [Fact]
    public void Close_WithRemainingBalance_Fails()
    {
        var account = TestData.OpenAccount(10m);

        var result = account.Close();

        // خطای قبلی (InsufficientFunds) علت واقعی را توضیح نمی‌داد: مشکل «موجودی ناکافی» نیست،
        // «نمی‌توان حساب با موجودی غیرصفر را بست» است.
        Assert.True(result.IsFailure);
        Assert.Equal("Account.CloseRequiresZeroBalance", result.Error!.Code);
        Assert.Equal(AccountStatus.Active, account.Status);
    }

    [Fact]
    public void Freeze_WhenAlreadyFrozen_FailsWithSpecificCode()
    {
        var account = TestData.OpenAccount();
        Assert.True(account.Freeze("review").IsSuccess);

        var result = account.Freeze("again");

        Assert.True(result.IsFailure);
        Assert.Equal("Account.AlreadyFrozen", result.Error!.Code);
        Assert.Equal(AccountStatus.Frozen, account.Status);
    }

    [Fact]
    public void Close_WithZeroBalance_ThenCredit_Fails()
    {
        var account = TestData.OpenAccount();
        Assert.True(account.Close().IsSuccess);

        var result = account.Credit(TestData.Irr(10m));

        Assert.True(result.IsFailure);
        Assert.Equal("Account.Closed", result.Error!.Code);
    }
}
