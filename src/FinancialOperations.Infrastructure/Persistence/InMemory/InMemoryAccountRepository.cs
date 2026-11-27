using System.Collections.Concurrent;
using FinancialOperations.Application.Abstractions;
using FinancialOperations.Domain.Accounts;

namespace FinancialOperations.Infrastructure.Persistence.InMemory;

/// <summary>پیاده‌سازی موقت فاز ۲؛ در فاز ۳ جای خود را به EF Core می‌دهد.</summary>
public sealed class InMemoryAccountRepository : IAccountRepository
{
    private readonly ConcurrentDictionary<Guid, Account> _accounts = new();

    public Task<Account?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_accounts.GetValueOrDefault(id));

    public Task<Account?> FindByNumberAsync(string accountNumber, CancellationToken cancellationToken) =>
        Task.FromResult(_accounts.Values.FirstOrDefault(account =>
            string.Equals(account.Number.Value, accountNumber, StringComparison.OrdinalIgnoreCase)));

    public Task<IReadOnlyList<Account>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Account>>(
            _accounts.Values
                .Where(account => account.CustomerId == customerId)
                .OrderBy(account => account.OpenedAt)
                .ToList());

    public void Add(Account account) => _accounts[account.Id] = account;
}
