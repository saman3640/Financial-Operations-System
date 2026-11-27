using FinancialOperations.Domain.Customers;

namespace FinancialOperations.UnitTests.Domain;

public sealed class PersonNameTests
{
    [Fact]
    public void Create_TrimsParts()
    {
        var name = PersonName.Create("  Saman ", " Ashrafzadeh Nik  ");

        Assert.True(name.IsSuccess);
        Assert.Equal("Saman", name.Value.FirstName);
        Assert.Equal("Ashrafzadeh Nik", name.Value.LastName);
        Assert.Equal("Saman Ashrafzadeh Nik", name.Value.FullName);
    }

    [Theory]
    [InlineData(null, "Doe")]
    [InlineData("", "Doe")]
    [InlineData("   ", "Doe")]
    public void Create_WithoutFirstName_Fails(string? firstName, string lastName)
    {
        var name = PersonName.Create(firstName, lastName);

        Assert.True(name.IsFailure);
        Assert.Equal("PersonName.FirstNameRequired", name.Error!.Code);
    }

    [Theory]
    [InlineData("John", null)]
    [InlineData("John", "   ")]
    public void Create_WithoutLastName_Fails(string firstName, string? lastName)
    {
        var name = PersonName.Create(firstName, lastName);

        Assert.True(name.IsFailure);
        Assert.Equal("PersonName.LastNameRequired", name.Error!.Code);
    }

    [Fact]
    public void Create_WithTooLongPart_Fails()
    {
        var name = PersonName.Create(new string('a', PersonName.MaxLength + 1), "Doe");

        Assert.True(name.IsFailure);
        Assert.Equal("PersonName.TooLong", name.Error!.Code);
    }
}
