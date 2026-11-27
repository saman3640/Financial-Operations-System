using FinancialOperations.Api.Infrastructure;
using FinancialOperations.Application;
using FinancialOperations.Infrastructure;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Problem Details (RFC 9457) برای خطاهای اعتبارسنجی، خطاهای دامنه و خطاهای پیش‌بینی‌نشده.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Info.Title = "FinancialOperations API";
        document.Info.Version = "v1";
        document.Info.Description =
            "شبیه‌سازی آموزشی عملیات مالی: مشتری، حساب و انتقال وجه تک‌ارزی. " +
            "خطاها با RFC 9457 (Problem Details) و کد پایدار دامنه برگردانده می‌شوند.";
        return Task.CompletedTask;
    });
});

// اعتبارسنجی خودکار [ApiController] را با قرارداد خطای پروژه یکسان می‌کنیم.
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = ApiProblemDetails.InvalidModelState;
});

// Composition root: تنها جایی که لایه‌ها به هم وصل می‌شوند.
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
