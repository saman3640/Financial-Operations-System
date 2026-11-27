var builder = WebApplication.CreateBuilder(args);

// OpenAPI (Microsoft.AspNetCore.OpenApi) برای تولید قرارداد API و صفحه‌ی Scalar/Swagger.
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();
