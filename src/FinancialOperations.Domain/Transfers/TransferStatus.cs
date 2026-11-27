namespace FinancialOperations.Domain.Transfers;

/// <summary>
/// چرخه‌ی عمر «عملیات انتقال» (نه سطر دفتر).
/// <para>
/// نگاشت <c>TransactionStatus</c> صورت مسئله به این مفاهیم:
/// <c>Pending</c>، <c>Completed</c>، <c>Failed</c>، <c>Reversed</c> (برگشت با انتقال جبرانی).
/// </para>
/// </summary>
public enum TransferStatus
{
    Pending = 0,
    Completed = 1,
    Failed = 2,
    Reversed = 3
}
