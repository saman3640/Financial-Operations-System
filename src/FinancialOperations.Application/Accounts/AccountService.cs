using FinancialOperations.Application.Abstractions;
using FinancialOperations.Application.Common;
using FinancialOperations.Domain.Accounts;
using FinancialOperations.Domain.Common;

namespace FinancialOperations.Application.Accounts;

/// <summary>Use Caseهای حساب: افتتاح، واریز، انجماد، فعال‌سازی و بستن.</summary>
public sealed class AccountService(
    IAccountRepository accounts,
    ICustomerRepository customers,
    IClock clock)
{
    public async Task<Result<Account>> OpenAsync(
        Guid customerId,
        string? accountNumber,
        string? currency,
        CancellationToken cancellationToken)
    {
        if (customerId == Guid.Empty)
        {
            return AccountErrors.EmptyCustomerId;
        }

        var customer = await customers.FindAsync(customerId, cancellationToken);
        if (customer is null)
        {
            return ApplicationErrors.CustomerNotFound;
        }

        if (!customer.IsActive)
        {
            return ApplicationErrors.CustomerNotActive;
        }

        var number = AccountNumber.Create(accountNumber);
        if (number.IsFailure)
        {
            return number.Error!;
        }

        if (!Enum.TryParse<Currency>(currency, ignoreCase: true, out var parsedCurrency)
            || !Enum.IsDefined(parsedCurrency))
        {
            return MoneyErrors.UnsupportedCurrency(currency);
        }

        var duplicate = await accounts.FindByNumberAsync(number.Value.Value, cancellationToken);
        if (duplicate is not null)
        {
            return ApplicationErrors.AccountNumberAlreadyExists;
        }

        var account = Account.Open(customerId, number.Value, parsedCurrency, clock.UtcNow);
        if (account.IsFailure)
        {
            return account.Error!;
        }

        accounts.Add(account.Value);
        return account;
    }

    public async Task<Result<Account>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var account = await accounts.FindAsync(id, cancellationToken);
        if (account is null)
        {
            return ApplicationErrors.AccountNotFound;
        }

        return Result.Success(account);
    }

    public Task<IReadOnlyList<Account>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken) =>
        accounts.ListByCustomerAsync(customerId, cancellationToken);

    public async Task<Result<Account>> DepositAsync(Guid id, decimal amount, CancellationToken cancellationToken)
    {
        var account = await accounts.FindAsync(id, cancellationToken);
        if (account is null)
        {
            return ApplicationErrors.AccountNotFound;
        }

        // ارز از خود حساب می‌آید: مشتری نباید بتواند ارز حساب را از بدنه‌ی درخواست عوض کند.
        var money = Money.Create(amount, account.Currency);
        if (money.IsFailure)
        {
            return money.Error!;
        }

        var credit = account.Credit(money.Value);
        if (credit.IsFailure)
        {
            return credit.Error!;
        }

        return Result.Success(account);
    }

    public async Task<Result<Account>> FreezeAsync(Guid id, string? reason, CancellationToken cancellationToken)
    {
        var account = await accounts.FindAsync(id, cancellationToken);
        if (account is null)
        {
            return ApplicationErrors.AccountNotFound;
        }

        var change = account.Freeze(reason ?? string.Empty);
        return change.IsFailure ? change.Error! : Result.Success(account);
    }

    public async Task<Result<Account>> ActivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var account = await accounts.FindAsync(id, cancellationToken);
        if (account is null)
        {
            return ApplicationErrors.AccountNotFound;
        }

        var change = account.Activate();
        return change.IsFailure ? change.Error! : Result.Success(account);
    }

    public async Task<Result<Account>> CloseAsync(Guid id, CancellationToken cancellationToken)
    {
        var account = await accounts.FindAsync(id, cancellationToken);
        if (account is null)
        {
            return ApplicationErrors.AccountNotFound;
        }

        var change = account.Close();
        return change.IsFailure ? change.Error! : Result.Success(account);
    }
}
