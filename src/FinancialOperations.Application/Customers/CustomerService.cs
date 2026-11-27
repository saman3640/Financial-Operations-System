using FinancialOperations.Application.Abstractions;
using FinancialOperations.Application.Common;
using FinancialOperations.Domain.Common;
using FinancialOperations.Domain.Customers;

namespace FinancialOperations.Application.Customers;

/// <summary>
/// Use Caseهای مشتری. هیچ دانشی از HTTP ندارد؛ ورودی خام می‌گیرد و <see cref="Result{T}"/> برمی‌گرداند
/// تا API بتواند خطا را به Problem Details نگاشت کند.
/// </summary>
public sealed class CustomerService(ICustomerRepository customers, IClock clock)
{
    public async Task<Result<Customer>> RegisterAsync(
        string? firstName,
        string? lastName,
        string? email,
        CancellationToken cancellationToken)
    {
        var name = PersonName.Create(firstName, lastName);
        if (name.IsFailure)
        {
            return name.Error!;
        }

        var emailResult = Email.Create(email);
        if (emailResult.IsFailure)
        {
            return emailResult.Error!;
        }

        // یکتایی ایمیل قاعده‌ی سطح مجموعه است، نه یک Aggregate؛ پس اینجا بررسی می‌شود.
        var existing = await customers.FindByEmailAsync(emailResult.Value.Value, cancellationToken);
        if (existing is not null)
        {
            return ApplicationErrors.CustomerEmailAlreadyExists;
        }

        var customer = Customer.Register(name.Value, emailResult.Value, clock.UtcNow);
        if (customer.IsFailure)
        {
            return customer.Error!;
        }

        customers.Add(customer.Value);
        return customer;
    }

    public async Task<Result<Customer>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var customer = await customers.FindAsync(id, cancellationToken);
        if (customer is null)
        {
            return ApplicationErrors.CustomerNotFound;
        }

        return Result.Success(customer);
    }

    public Task<IReadOnlyList<Customer>> ListAsync(CancellationToken cancellationToken) =>
        customers.ListAsync(cancellationToken);

    public async Task<Result<Customer>> SuspendAsync(Guid id, string? reason, CancellationToken cancellationToken)
    {
        var found = await GetAsync(id, cancellationToken);
        if (found.IsFailure)
        {
            return found.Error!;
        }

        var change = found.Value.Suspend(reason ?? string.Empty);
        return change.IsFailure ? change.Error! : found;
    }

    public async Task<Result<Customer>> ActivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var found = await GetAsync(id, cancellationToken);
        if (found.IsFailure)
        {
            return found.Error!;
        }

        var change = found.Value.Activate();
        return change.IsFailure ? change.Error! : found;
    }

    public async Task<Result<Customer>> CloseAsync(Guid id, CancellationToken cancellationToken)
    {
        var found = await GetAsync(id, cancellationToken);
        if (found.IsFailure)
        {
            return found.Error!;
        }

        var change = found.Value.Close();
        return change.IsFailure ? change.Error! : found;
    }
}
