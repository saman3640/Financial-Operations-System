using FinancialOperations.Domain.Customers;

namespace FinancialOperations.UnitTests.Domain;

public sealed class CustomerTests
{
    private static Customer Register() =>
        Customer.Register(
            PersonName.Create("Saman", "Ashrafzadeh").Value,
            Email.Create("saman@example.com").Value,
            TestData.Now).Value;

    [Fact]
    public void Register_CreatesActiveCustomerWithIdentity()
    {
        var customer = Register();

        Assert.NotEqual(Guid.Empty, customer.Id);
        Assert.Equal(CustomerStatus.Active, customer.Status);
        Assert.True(customer.IsActive);
        Assert.Equal(TestData.Now, customer.RegisteredAt);
        Assert.Null(customer.SuspensionReason);
    }

    [Fact]
    public void Register_GivesEachCustomerUniqueId()
    {
        Assert.NotEqual(Register().Id, Register().Id);
    }

    [Fact]
    public void Suspend_WithReason_SetsStatusAndTrimsReason()
    {
        var customer = Register();

        var result = customer.Suspend("  fraud investigation  ");

        Assert.True(result.IsSuccess);
        Assert.Equal(CustomerStatus.Suspended, customer.Status);
        Assert.False(customer.IsActive);
        Assert.Equal("fraud investigation", customer.SuspensionReason);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Suspend_WithoutReason_Fails(string? reason)
    {
        var customer = Register();

        var result = customer.Suspend(reason!);

        Assert.True(result.IsFailure);
        Assert.Equal("Customer.ReasonRequired", result.Error!.Code);
        Assert.Equal(CustomerStatus.Active, customer.Status);
    }

    [Fact]
    public void Suspend_Twice_Fails()
    {
        var customer = Register();
        customer.Suspend("first");

        var result = customer.Suspend("second");

        Assert.True(result.IsFailure);
        Assert.Equal("Customer.AlreadySuspended", result.Error!.Code);
    }

    [Fact]
    public void Activate_AfterSuspend_RestoresActiveStatus()
    {
        var customer = Register();
        customer.Suspend("review");

        var result = customer.Activate();

        Assert.True(result.IsSuccess);
        Assert.Equal(CustomerStatus.Active, customer.Status);
        Assert.Null(customer.SuspensionReason);
    }

    [Fact]
    public void Activate_WhenNotSuspended_Fails()
    {
        var result = Register().Activate();

        Assert.True(result.IsFailure);
        Assert.Equal("Customer.NotSuspended", result.Error!.Code);
    }

    [Fact]
    public void Close_ThenSuspend_Fails()
    {
        var customer = Register();
        customer.Close();

        var result = customer.Suspend("late reason");

        Assert.True(result.IsFailure);
        Assert.Equal("Customer.Closed", result.Error!.Code);
        Assert.Equal(CustomerStatus.Closed, customer.Status);
    }

    [Fact]
    public void Close_Twice_Fails()
    {
        var customer = Register();
        customer.Close();

        var result = customer.Close();

        Assert.True(result.IsFailure);
        Assert.Equal("Customer.AlreadyClosed", result.Error!.Code);
    }
}
