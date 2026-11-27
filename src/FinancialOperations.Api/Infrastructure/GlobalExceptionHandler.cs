using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOperations.Api.Infrastructure;

/// <summary>
/// آخرین سد دفاعی: خطای پیش‌بینی‌نشده هرگز stack trace یا پیام داخلی را به کلاینت نمی‌دهد،
/// اما با همان قرارداد Problem Details و همراه <c>traceId</c> پاسخ می‌دهد.
/// </summary>
public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(
            exception,
            "Unhandled exception for {Method} {Path}",
            httpContext.Request.Method,
            httpContext.Request.Path);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = ApiProblemDetails.Create(
                StatusCodes.Status500InternalServerError,
                ApiProblemDetails.UnexpectedErrorCode,
                "An unexpected error occurred. Use traceId to correlate with server logs.",
                httpContext)
        });
    }
}
