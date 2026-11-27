namespace FinancialOperations.Domain.Transfers;

/// <summary>
/// جهت سطر دفتر نسبت به حساب: برداشت (بدهکار) یا واریز (بستانکار).
/// </summary>
public enum LedgerDirection
{
    Debit = 0,
    Credit = 1
}
