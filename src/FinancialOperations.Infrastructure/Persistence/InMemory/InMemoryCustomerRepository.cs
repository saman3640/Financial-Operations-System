using System.Collections.Concurrent;
using FinancialOperations.Application.Abstractions;
using FinancialOperations.Domain.Customers;

namespace FinancialOperations.Infrastructure.Persistence.InMemory;

/// <summary>
/// پیاده‌سازی موقت درون‌حافظه‌ای برای فاز ۲.
/// <para>
/// صادقانه یک «ذخیره‌گاه» است، نه پایگاه‌داده: با restart برنامه داده‌ها پاک می‌شوند و
/// تضمین هم‌زمانی/اتمیک ندارد. در فاز ۳ با EF Core و SQL Server جایگزین می‌شود.
/// </para>
/// </summary>
public sealed class InMemoryCustomerRepository : ICustomerRepository
{
    private readonly ConcurrentDictionary<Guid, Customer> _customers = new();

    public Task<Customer?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_customers.GetValueOrDefault(id));

    public Task<Customer?> FindByEmailAsync(string email, CancellationToken cancellationToken) =>
        Task.FromResult(_customers.Values.FirstOrDefault(customer =>
            string.Equals(customer.Email.Value, email, StringComparison.OrdinalIgnoreCase)));

    public Task<IReadOnlyList<Customer>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Customer>>(
            _customers.Values.OrderBy(customer => customer.RegisteredAt).ToList());

    public void Add(Customer customer) => _customers[customer.Id] = customer;
}
