using System.ComponentModel.DataAnnotations;

namespace FinancialOperations.Contracts.Customers;

/// <summary>
/// بدنه‌ی درخواست ثبت مشتری.
/// <para>
/// اینجا فقط «شکل درخواست» کنترل می‌شود (حضور، طول، قالب ایمیل) تا ورودی بد قبل از رسیدن به دامنه رد شود؛
/// قواعد کسب‌وکار (نرمال‌سازی، یکتایی ایمیل) جای خودش در دامنه و Application است.
/// </para>
/// </summary>
public sealed record RegisterCustomerRequest(
    [Required(AllowEmptyStrings = false), MaxLength(100)] string? FirstName,
    [Required(AllowEmptyStrings = false), MaxLength(100)] string? LastName,
    [Required(AllowEmptyStrings = false), MaxLength(254), EmailAddress] string? Email);

public sealed record SuspendCustomerRequest(
    [Required(AllowEmptyStrings = false), MaxLength(500)] string? Reason);

public sealed record CustomerResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string Status,
    DateTimeOffset RegisteredAt,
    string? SuspensionReason);
