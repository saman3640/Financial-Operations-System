using FinancialOperations.Contracts.Accounts;
using FinancialOperations.Contracts.Customers;
using FinancialOperations.Contracts.Transfers;
using FinancialOperations.Domain.Accounts;
using FinancialOperations.Domain.Customers;
using FinancialOperations.Domain.Transfers;

namespace FinancialOperations.Api.Mappings;

/// <summary>
/// تبدیل موجودیت دامنه به DTO قراردادی.
/// <para>
/// این تبدیل در API انجام می‌شود چون `Contracts` عمداً به `Domain` وابسته نیست (نه برعکس).
/// خروجی، شکل پایدار API است و موجودیت دامنه هرگز مستقیم serialize نمی‌شود.
/// </para>
/// </summary>
internal static class ApiMappings
{
    public static CustomerResponse ToResponse(this Customer customer) => new(
        customer.Id,
        customer.Name.FirstName,
        customer.Name.LastName,
        customer.Email.Value,
        customer.Status.ToString(),
        customer.RegisteredAt,
        customer.SuspensionReason);

    public static AccountResponse ToResponse(this Account account) => new(
        account.Id,
        account.CustomerId,
        account.Number.Value,
        account.Currency.ToString(),
        account.Balance.Amount,
        account.AvailableBalance.Amount,
        account.Status.ToString(),
        account.OpenedAt);

    public static TransferResponse ToResponse(this Transfer transfer) => new(
        transfer.Id,
        transfer.SourceAccountId,
        transfer.DestinationAccountId,
        transfer.Amount.Amount,
        transfer.Amount.Currency.ToString(),
        transfer.Status.ToString(),
        transfer.Reference.Value,
        transfer.IdempotencyKey,
        transfer.ReversalOfTransferId,
        transfer.ReversedByTransferId,
        transfer.RequestedAt,
        transfer.CompletedAt,
        transfer.FailedAt,
        transfer.FailureReason,
        transfer.LedgerEntries.Select(entry => new LedgerEntryResponse(
            entry.Id,
            entry.AccountId,
            entry.Direction.ToString(),
            entry.Amount.Amount,
            entry.BalanceAfter.Amount,
            entry.OccurredAt)).ToList());
}
