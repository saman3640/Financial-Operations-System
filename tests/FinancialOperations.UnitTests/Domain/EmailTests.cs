using FinancialOperations.Domain.Customers;

namespace FinancialOperations.UnitTests.Domain;

public sealed class EmailTests
{
    [Theory]
    [InlineData("  Saman@Example.COM ", "saman@example.com")]
    [InlineData("a.b+tag@sub.example.org", "a.b+tag@sub.example.org")]
    public void Create_NormalizesToLowercaseAndTrimmed(string input, string expected)
    {
        var email = Email.Create(input);

        Assert.True(email.IsSuccess);
        Assert.Equal(expected, email.Value.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithMissingValue_Fails(string? input)
    {
        var email = Email.Create(input);

        Assert.True(email.IsFailure);
        Assert.Equal("Email.Required", email.Error!.Code);
    }

    [Theory]
    [InlineData("no-at-sign")]
    [InlineData("two@@example.com")]
    [InlineData("@example.com")]
    [InlineData("user@")]
    [InlineData("user@localhost")]
    [InlineData("user@example.")]
    [InlineData("user@.example.com")]
    [InlineData("user name@example.com")]
    public void Create_WithInvalidFormat_Fails(string input)
    {
        var email = Email.Create(input);

        Assert.True(email.IsFailure);
        Assert.Equal("Email.InvalidFormat", email.Error!.Code);
    }

    [Fact]
    public void Create_EqualToSameValue_IsValueEqual()
    {
        Assert.Equal(Email.Create("a@b.com").Value, Email.Create("A@B.com").Value);
    }
}
