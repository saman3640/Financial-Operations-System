using FinancialOperations.Application.Abstractions;

namespace FinancialOperations.Infrastructure.Time;

/// <summary>پیاده‌سازی واقعی <see cref="IClock"/>؛ همه‌ی زمان‌ها UTC هستند.</summary>
public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
