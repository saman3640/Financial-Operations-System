using System.ComponentModel.DataAnnotations;

namespace FinancialOperations.Contracts.Accounts;

/// <summary>بدنه‌ی درخواست افتتاح حساب. ارز به‌صورت نام enum (`Irr`, `Usd`, `Eur`) فرستاده می‌شود.</summary>
public sealed record OpenAccountRequest(
    [Required] Guid CustomerId,
    [Required, StringLength(24, MinimumLength = 24)] string? AccountNumber,
    [Required(AllowEmptyStrings = false)] string? Currency);

/// <summary>واریز به حساب (در این شبیه‌سازی، تنها راه شارژ اولیه حساب).</summary>
public sealed record DepositRequest(
    [Range(typeof(decimal), "0.0001", "999999999999999.9999")] decimal Amount);

public sealed record FreezeAccountRequest(
    [Required(AllowEmptyStrings = false), MaxLength(500)] string? Reason);

public sealed record AccountResponse(
    Guid Id,
    Guid CustomerId,
    string AccountNumber,
    string Currency,
    decimal Balance,
    decimal AvailableBalance,
    string Status,
    DateTimeOffset OpenedAt);
