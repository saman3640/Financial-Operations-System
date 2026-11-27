using FinancialOperations.Application.Accounts;
using FinancialOperations.Application.Customers;
using FinancialOperations.Application.Transfers;
using Microsoft.Extensions.DependencyInjection;

namespace FinancialOperations.Application;

public static class DependencyInjection
{
    /// <summary>ثبت Use Caseها. Composition root فقط این متد را صدا می‌زند.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CustomerService>();
        services.AddScoped<AccountService>();
        services.AddScoped<TransferService>();
        return services;
    }
}
