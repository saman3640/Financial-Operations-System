using System.Collections.Concurrent;
using FinancialOperations.Application.Abstractions;
using FinancialOperations.Domain.Transfers;

namespace FinancialOperations.Infrastructure.Persistence.InMemory;

/// <summary>پیاده‌سازی موقت فاز ۲؛ در فاز ۳ ایندکس یکتای idempotency در SQL Server جایش را می‌گیرد.</summary>
public sealed class InMemoryTransferRepository : ITransferRepository
{
    private readonly ConcurrentDictionary<Guid, Transfer> _transfers = new();

    public Task<Transfer?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_transfers.GetValueOrDefault(id));

    public Task<Transfer?> FindByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken) =>
        Task.FromResult(_transfers.Values.FirstOrDefault(transfer =>
            string.Equals(transfer.IdempotencyKey, idempotencyKey, StringComparison.Ordinal)));

    public Task<IReadOnlyList<Transfer>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Transfer>>(
            _transfers.Values.OrderByDescending(transfer => transfer.RequestedAt).ToList());

    public void Add(Transfer transfer) => _transfers[transfer.Id] = transfer;
}
