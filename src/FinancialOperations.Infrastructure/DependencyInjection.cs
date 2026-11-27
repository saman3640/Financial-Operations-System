using FinancialOperations.Application.Abstractions;
using FinancialOperations.Infrastructure.Persistence.InMemory;
using FinancialOperations.Infrastructure.Time;
using Microsoft.Extensions.DependencyInjection;

namespace FinancialOperations.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// ثبت پیاده‌سازی‌های زیرساخت.
    /// <para>
    /// فاز ۲: مخزن‌های درون‌حافظه‌ای. فاز ۳: `DbContext`، مخزن‌های EF Core و SQL Server
    /// با همان اینترفیس‌ها ثبت می‌شوند؛ Application تغییری نمی‌کند.
    /// </para>
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<ICustomerRepository, InMemoryCustomerRepository>();
        services.AddSingleton<IAccountRepository, InMemoryAccountRepository>();
        services.AddSingleton<ITransferRepository, InMemoryTransferRepository>();
        return services;
    }
}
