namespace FinancialOperations.Application.Abstractions;

/// <summary>
/// منبع زمان به‌صورت پورت. تست‌ها زمان ثابت می‌دهند و رفتار «تاریخ ثبت» قابل پیش‌بینی می‌ماند.
/// </summary>
public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
