using FinancialOperations.Domain.Accounts;
using FinancialOperations.Domain.Common;
using FinancialOperations.Domain.Transfers;

namespace FinancialOperations.UnitTests.Domain;

/// <summary>ساخت داده‌ی تست دامنه، بدون پایگاه‌داده و بدون تصادفی‌بودن.</summary>
internal static class TestData
{
    public static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    public const string ValidAccountNumber = "IR1234567890123456789012";

    public static Money Irr(decimal amount) => Money.Create(amount, Currency.Irr).Value;

    public static Money Usd(decimal amount) => Money.Create(amount, Currency.Usd).Value;

    public static AccountNumber Number() => AccountNumber.Create(ValidAccountNumber).Value;

    public static TransferReference Reference(string value = "TRF-2026-000123") =>
        TransferReference.Create(value).Value;

    /// <summary>حساب فعال با موجودی اولیه (موجودی از راه Credit ساخته می‌شود، نه با setter).</summary>
    public static Account OpenAccount(decimal initialBalance = 0m, Currency currency = Currency.Irr)
    {
        var account = Account.Open(Guid.NewGuid(), Number(), currency, Now).Value;
        if (initialBalance > 0m)
        {
            var credit = account.Credit(Money.Create(initialBalance, currency).Value);
            Assert.True(credit.IsSuccess, credit.Error?.ToString());
        }

        return account;
    }
}
