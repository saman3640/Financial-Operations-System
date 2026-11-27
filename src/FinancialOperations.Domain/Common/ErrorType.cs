namespace FinancialOperations.Domain.Common;

/// <summary>
/// دسته‌بندی خطای دامنه. لایه‌ی API (فاز ۲) این دسته را به کد وضعیت HTTP نگاشت می‌کند،
/// بنابراین دامنه به ASP.NET Core وابسته نمی‌شود.
/// </summary>
public enum ErrorType
{
    /// <summary>ورودی یا قاعده‌ی کسب‌وکار نقض شده است (نقض Invariant).</summary>
    Validation = 0,

    /// <summary>چیزی که باید وجود داشته باشد، وجود ندارد.</summary>
    NotFound = 1,

    /// <summary>تضاد با وضعیت فعلی سیستم (مثلاً وضعیت نامعتبر برای عملیات).</summary>
    Conflict = 2,

    /// <summary>اجازه‌ی انجام عملیات وجود ندارد.</summary>
    Forbidden = 3,

    /// <summary>خطای غیرمنتظره‌ی دامنه.</summary>
    Failure = 4
}
