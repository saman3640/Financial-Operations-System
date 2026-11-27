using FinancialOperations.Domain.Accounts;

namespace FinancialOperations.UnitTests.Domain;

public sealed class AccountNumberTests
{
    [Theory]
    [InlineData("IR1234567890123456789012")]
    [InlineData(" ir1234567890123456789012 ")]
    [InlineData("IR 1234 5678 9012 3456 7890 12")]
    public void Create_NormalizesPrefixAndSpaces(string input)
    {
        var number = AccountNumber.Create(input);

        Assert.True(number.IsSuccess);
        Assert.Equal("IR1234567890123456789012", number.Value.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithMissingValue_Fails(string? input)
    {
        var number = AccountNumber.Create(input);

        Assert.True(number.IsFailure);
        Assert.Equal("AccountNumber.Required", number.Error!.Code);
    }

    [Fact]
    public void Create_WithWrongLength_Fails()
    {
        var number = AccountNumber.Create("IR123");

        Assert.True(number.IsFailure);
        Assert.Equal("AccountNumber.InvalidLength", number.Error!.Code);
    }

    [Fact]
    public void Create_WithWrongPrefix_Fails()
    {
        var number = AccountNumber.Create("DE1234567890123456789012");

        Assert.True(number.IsFailure);
        Assert.Equal("AccountNumber.InvalidPrefix", number.Error!.Code);
    }

    [Fact]
    public void Create_WithLettersAfterPrefix_Fails()
    {
        var number = AccountNumber.Create("IR12345678901234567890AB");

        Assert.True(number.IsFailure);
        Assert.Equal("AccountNumber.InvalidCharacters", number.Error!.Code);
    }
}
