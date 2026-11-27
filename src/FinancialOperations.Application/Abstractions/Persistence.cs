using FinancialOperations.Domain.Accounts;
using FinancialOperations.Domain.Customers;
using FinancialOperations.Domain.Transfers;

namespace FinancialOperations.Application.Abstractions;

/// <summary>
/// پورت ذخیره‌سازی مشتری.
/// <para>
/// عمداً کوچک و Aggregate-محور است: فقط عملیاتی که Use Caseها لازم دارند.
/// در فاز ۲ پیاده‌سازی درون‌حافظه‌ای دارد و در فاز ۳ با EF Core جایگزین می‌شود، بدون تغییر Application.
/// </para>
/// </summary>
public interface ICustomerRepository
{
    Task<Customer?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<Customer?> FindByEmailAsync(string email, CancellationToken cancellationToken);

    Task<IReadOnlyList<Customer>> ListAsync(CancellationToken cancellationToken);

    void Add(Customer customer);
}

public interface IAccountRepository
{
    Task<Account?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<Account?> FindByNumberAsync(string accountNumber, CancellationToken cancellationToken);

    Task<IReadOnlyList<Account>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken);

    void Add(Account account);
}

public interface ITransferRepository
{
    Task<Transfer?> FindAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>کلید idempotency برای تشخیص «همان درخواست تکراری» است، نه یک شناسه‌ی نمایشی.</summary>
    Task<Transfer?> FindByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken);

    Task<IReadOnlyList<Transfer>> ListAsync(CancellationToken cancellationToken);

    void Add(Transfer transfer);
}
