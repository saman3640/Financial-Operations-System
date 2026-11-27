namespace FinancialOperations.Domain.Common;

/// <summary>
/// نتیجه‌ی یک عملیات دامنه: یا موفق است یا شامل یک <see cref="Common.Error"/>.
/// <para>
/// قواعد کسب‌وکار با استثنا بیان نمی‌شوند؛ «موجودی ناکافی» یک پاسخ معتبر است، نه یک باگ.
/// استثنا فقط برای خطای برنامه‌نویسی (مثل خواندن <see cref="Result{T}.Value"/> از نتیجه‌ی ناموفق) می‌ماند.
/// </para>
/// </summary>
public class Result
{
    protected Result(bool isSuccess, Error? error)
    {
        if (isSuccess && error is not null)
        {
            throw new InvalidOperationException("A successful result cannot carry an error.");
        }

        if (!isSuccess && error is null)
        {
            throw new InvalidOperationException("A failed result must carry an error.");
        }

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    /// <summary>خطا در صورت شکست؛ در صورت موفقیت <c>null</c>.</summary>
    public Error? Error { get; }

    public static Result Success() => new(true, null);

    public static Result Failure(Error error) => new(false, error);

    public static Result<T> Success<T>(T value) => new(value);

    public static Result<T> Failure<T>(Error error) => new(error);

    /// <summary>اجازه می‌دهد <c>return SomeErrors.X;</c> مستقیماً برگردانده شود.</summary>
    public static implicit operator Result(Error error) => Failure(error);
}

/// <summary>نتیجه‌ی موفق همراه مقدار، یا شکست همراه خطا.</summary>
public sealed class Result<T> : Result
{
    private readonly T? _value;

    internal Result(T value)
        : base(true, null)
    {
        _value = value;
    }

    internal Result(Error error)
        : base(false, error)
    {
        _value = default;
    }

    /// <summary>مقدار نتیجه. دسترسی به آن در حالت شکست، خطای برنامه‌نویسی است.</summary>
    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException($"Cannot access the value of a failed result ({Error}).");

    public static implicit operator Result<T>(Error error) => new(error);
}
