namespace FinancialOperations.Domain.Common;

/// <summary>
/// خطای دامنه به‌صورت داده (نه استثنا).
/// <para>
/// <see cref="Code"/> شناسه‌ی پایدار و ماشین‌خوان است (برای کلاینت، لاگ و تست) و
/// <see cref="Message"/> توضیح انسانی. پیام را می‌توان در لایه‌ی ترجمه/API تغییر داد
/// بدون آنکه قرارداد با کلاینت بشکند.
/// </para>
/// </summary>
public sealed record Error(string Code, string Message, ErrorType Type = ErrorType.Validation)
{
    public static Error Validation(string code, string message) => new(code, message, ErrorType.Validation);

    public static Error NotFound(string code, string message) => new(code, message, ErrorType.NotFound);

    public static Error Conflict(string code, string message) => new(code, message, ErrorType.Conflict);

    public static Error Forbidden(string code, string message) => new(code, message, ErrorType.Forbidden);

    public static Error Failure(string code, string message) => new(code, message, ErrorType.Failure);

    public override string ToString() => $"{Code}: {Message}";
}
