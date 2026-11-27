using FinancialOperations.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOperations.Api.Infrastructure;

/// <summary>تبدیل نتیجه‌ی ناموفق دامنه به پاسخ HTTP استاندارد، بدون تکرار کد در هر endpoint.</summary>
public static class ResultExtensions
{
    public static ObjectResult ToProblem(this Result result, HttpContext httpContext)
    {
        var error = result.Error
            ?? throw new InvalidOperationException("A successful result has no error to map to Problem Details.");

        return ApiProblemDetails.FromError(error, httpContext);
    }
}
