using FinancialOperations.Domain.Transfers;

namespace FinancialOperations.UnitTests.Domain;

public sealed class TransferReferenceTests
{
    [Fact]
    public void Create_NormalizesToUppercase()
    {
        var reference = TransferReference.Create(" trf-2026-000123 ");

        Assert.True(reference.IsSuccess);
        Assert.Equal("TRF-2026-000123", reference.Value.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Create_WithMissingValue_Fails(string? input)
    {
        var reference = TransferReference.Create(input);

        Assert.True(reference.IsFailure);
        Assert.Equal("TransferReference.Required", reference.Error!.Code);
    }

    [Fact]
    public void Create_WithTooLongValue_Fails()
    {
        var reference = TransferReference.Create(new string('A', TransferReference.MaxLength + 1));

        Assert.True(reference.IsFailure);
        Assert.Equal("TransferReference.TooLong", reference.Error!.Code);
    }

    [Theory]
    [InlineData("TRF 2026 1")]
    [InlineData("TRF#1")]
    [InlineData("TRF-۱")]
    public void Create_WithInvalidCharacters_Fails(string input)
    {
        var reference = TransferReference.Create(input);

        Assert.True(reference.IsFailure);
        Assert.Equal("TransferReference.InvalidCharacters", reference.Error!.Code);
    }
}
