namespace FinancialOperations.Api.Infrastructure;

/// <summary>
/// نام مسیرها باید در کل برنامه یکتا باشد (ASP.NET Core آن‌ها را در یک جدول سراسری نگه می‌دارد)؛
/// بنابراین به‌جای <c>nameof(GetById)</c> از نام منبع‌محور استفاده می‌کنیم.
/// </summary>
public static class RouteNames
{
    public const string GetCustomerById = "GetCustomerById";
    public const string GetAccountById = "GetAccountById";
    public const string GetTransferById = "GetTransferById";
}
