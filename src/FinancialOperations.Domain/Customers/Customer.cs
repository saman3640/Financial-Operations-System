using FinancialOperations.Domain.Common;

namespace FinancialOperations.Domain.Customers;

/// <summary>
/// Aggregate Root مشتری: هویت، وضعیت دسترسی و اطلاعات تماس.
/// <para>
/// حساب‌ها عضو این Aggregate نیستند و فقط با <c>CustomerId</c> ارجاع داده می‌شوند؛
/// دلیل: تغییر موجودی باید مستقل از بارگذاری کل مشتری و با کنترل همزمانی جدا انجام شود.
/// </para>
/// </summary>
public sealed class Customer
{
    public const int MaxReasonLength = 500;

    private Customer(Guid id, PersonName name, Email email, DateTimeOffset registeredAt)
    {
        Id = id;
        Name = name;
        Email = email;
        Status = CustomerStatus.Active;
        RegisteredAt = registeredAt;
    }

    private Customer()
    {
        // برای ORM در فاز ۳.
        Name = null!;
        Email = null!;
    }

    public Guid Id { get; private set; }

    public PersonName Name { get; private set; }

    public Email Email { get; private set; }

    public CustomerStatus Status { get; private set; }

    public DateTimeOffset RegisteredAt { get; private set; }

    public string? SuspensionReason { get; private set; }

    public bool IsActive => Status == CustomerStatus.Active;

    /// <summary>ثبت مشتری جدید. اعتبارسنجی نام/ایمیل قبلاً در VOها انجام شده است.</summary>
    public static Result<Customer> Register(PersonName name, Email email, DateTimeOffset registeredAt)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(email);

        return Result.Success(new Customer(Guid.NewGuid(), name, email, registeredAt));
    }

    public Result Suspend(string reason)
    {
        if (Status == CustomerStatus.Closed)
        {
            return CustomerErrors.Closed;
        }

        if (Status == CustomerStatus.Suspended)
        {
            return CustomerErrors.AlreadySuspended;
        }

        var reasonError = ValidateReason(reason);
        if (reasonError is not null)
        {
            return reasonError;
        }

        Status = CustomerStatus.Suspended;
        SuspensionReason = reason.Trim();
        return Result.Success();
    }

    public Result Activate()
    {
        if (Status == CustomerStatus.Closed)
        {
            return CustomerErrors.Closed;
        }

        if (Status != CustomerStatus.Suspended)
        {
            return CustomerErrors.NotSuspended;
        }

        Status = CustomerStatus.Active;
        SuspensionReason = null;
        return Result.Success();
    }

    /// <summary>بستن مشتری قطعی است؛ بازگشت از آن در مدل فعلی وجود ندارد.</summary>
    public Result Close()
    {
        if (Status == CustomerStatus.Closed)
        {
            return CustomerErrors.AlreadyClosed;
        }

        Status = CustomerStatus.Closed;
        SuspensionReason = null;
        return Result.Success();
    }

    private static Error? ValidateReason(string? reason)
    {
        var normalized = reason?.Trim();
        if (string.IsNullOrEmpty(normalized))
        {
            return CustomerErrors.ReasonRequired;
        }

        return normalized.Length > MaxReasonLength
            ? CustomerErrors.ReasonTooLong(MaxReasonLength)
            : null;
    }
}
