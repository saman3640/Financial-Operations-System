using System.Diagnostics;
using FinancialOperations.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOperations.Api.Infrastructure;

/// <summary>
/// ساخت پاسخ‌های خطا بر اساس RFC 9457 (Problem Details).
/// <para>
/// یک شکل واحد برای همه‌ی خطاها: <c>status</c>, <c>title</c>, <c>detail</c>, <c>type</c>, <c>instance</c>
/// به‌علاوه‌ی دو extension اختصاصی:
/// <c>code</c> (کد پایدار دامنه برای کلاینت و لاگ) و <c>traceId</c> (برای پیگیری در لاگ/توزیع‌شده).
/// </para>
/// </summary>
public static class ApiProblemDetails
{
    public const string InvalidRequestCode = "Request.Invalid";
    public const string UnexpectedErrorCode = "Server.Unexpected";

    /// <summary>نگاشت نوع خطای دامنه به status code HTTP؛ تنها نقطه‌ای که این تصمیم گرفته می‌شود.</summary>
    public static int StatusFor(ErrorType type) => type switch
    {
        ErrorType.Validation => StatusCodes.Status400BadRequest,
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        ErrorType.Forbidden => StatusCodes.Status403Forbidden,
        _ => StatusCodes.Status500InternalServerError
    };

    public static ProblemDetails Create(int status, string code, string detail, HttpContext httpContext)
    {
        var problem = new ProblemDetails
        {
            Status = status,
            Title = TitleFor(status),
            Detail = detail,
            Type = $"https://httpstatuses.io/{status}",
            Instance = httpContext.Request.Path
        };

        problem.Extensions["code"] = code;
        problem.Extensions["traceId"] = TraceId(httpContext);
        return problem;
    }

    /// <summary>خطای دامنه/Application → پاسخ Problem Details با status متناسب با <see cref="Error.Type"/>.</summary>
    public static ObjectResult FromError(Error error, HttpContext httpContext)
    {
        var status = StatusFor(error.Type);
        return new ObjectResult(Create(status, error.Code, error.Message, httpContext))
        {
            StatusCode = status,
            ContentTypes = { "application/problem+json" }
        };
    }

    /// <summary>
    /// پاسخ اعتبارسنجی خودکار مدل (خطای شکل درخواست: فیلد غایب، قالب نامعتبر، بدنه‌ی نامعتبر).
    /// فهرست خطاهای هر فیلد در <c>errors</c> می‌ماند تا کلاینت بتواند به فیلد مشخص اشاره کند.
    /// </summary>
    public static IActionResult InvalidModelState(ActionContext context)
    {
        var problem = new ValidationProblemDetails(context.ModelState)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = TitleFor(StatusCodes.Status400BadRequest),
            Detail = "One or more validation errors occurred.",
            Type = "https://httpstatuses.io/400",
            Instance = context.HttpContext.Request.Path
        };

        problem.Extensions["code"] = InvalidRequestCode;
        problem.Extensions["traceId"] = TraceId(context.HttpContext);

        return new BadRequestObjectResult(problem)
        {
            ContentTypes = { "application/problem+json" }
        };
    }

    private static string TraceId(HttpContext httpContext) =>
        Activity.Current?.Id ?? httpContext.TraceIdentifier;

    private static string TitleFor(int status) => status switch
    {
        StatusCodes.Status400BadRequest => "Bad Request",
        StatusCodes.Status403Forbidden => "Forbidden",
        StatusCodes.Status404NotFound => "Not Found",
        StatusCodes.Status409Conflict => "Conflict",
        _ => "Internal Server Error"
    };
}
