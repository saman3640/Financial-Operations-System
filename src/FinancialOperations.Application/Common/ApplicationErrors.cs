using FinancialOperations.Domain.Common;

namespace FinancialOperations.Application.Common;

/// <summary>
/// خطاهایی که به «وضعیت ذخیره‌شده» بستگی دارند و در دامنه‌ی خالص قابل تشخیص نیستند
/// (مثلاً «مشتری وجود ندارد» نیاز به پرسیدن از مخزن دارد).
/// <para>
/// کدها همان قرارداد ماشین‌خوان API هستند؛ <see cref="ErrorType"/> تعیین می‌کند به کدام
/// status code نگاشت شوند (NotFound → 404، Conflict → 409).
/// </para>
/// </summary>
public static class ApplicationErrors
{
    public static readonly Error CustomerNotFound = Error.NotFound(
        "Customer.NotFound",
        "Customer was not found.");

    public static readonly Error AccountNotFound = Error.NotFound(
        "Account.NotFound",
        "Account was not found.");

    public static readonly Error TransferNotFound = Error.NotFound(
        "Transfer.NotFound",
        "Transfer was not found.");

    public static readonly Error CustomerEmailAlreadyExists = Error.Conflict(
        "Customer.EmailAlreadyExists",
        "A customer with this email already exists.");

    public static readonly Error AccountNumberAlreadyExists = Error.Conflict(
        "Account.AccountNumberAlreadyExists",
        "An account with this number already exists.");

    public static readonly Error CustomerNotActive = Error.Conflict(
        "Customer.NotActive",
        "Only an active customer can open a new account.");
}
