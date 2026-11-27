# ۰۵ — ASP.NET Core Web API: pipeline، اعتبارسنجی، Problem Details، OpenAPI

> سند آموزشی فاز ۲. موضوع این سند این است که یک Use Case تمیز چگونه بدون آلوده‌شدن به HTTP، پشت یک API قابل پیش‌بینی قرار می‌گیرد.

---

## ۱. این فناوری چیست؟

ASP.NET Core یک میزبان (host) و یک **pipeline** از middleware است: هر درخواست HTTP از بیرون وارد می‌شود، از چند لایه عبور می‌کند، به یک endpoint (کنترلر) می‌رسد و پاسخ از همان مسیر برمی‌گردد.

سه قطعه‌ی اصلی که در این فاز استفاده شده‌اند:

| قطعه | نقش |
|---|---|
| Middleware pipeline | ترتیب اجرای کارهای عرضی: مدیریت خطا، HTTPS، مسیریابی، احراز هویت (فاز ۶) |
| Controller + `[ApiController]` | دریافت ورودی، اعتبارسنجی خودکار، صدا زدن Use Case، برگرداندن status code |
| Problem Details (RFC 9457) | یک شکل استاندارد و ماشین‌خوان برای **همه‌ی** خطاها |

در این پروژه endpointها با **کنترلرهای نازک** ساخته شده‌اند، نه Minimal API. دلیل در بخش ۵ آمده است.

## ۲. چرا به آن نیاز داریم؟

دامنه و Application تا فاز ۱ فقط با تست واحد قابل استفاده بودند. یک سیستم مالی بدون مرز HTTP:

- هیچ کلاینتی (Blazor، MAUI، سرویس دیگر) نمی‌تواند از آن استفاده کند؛
- قواعد ورودی (فیلد غایب، ایمیل بدشکل، مبلغ منفی) جایی برای اجرا ندارند؛
- خطاها شکل مشخصی ندارند و کلاینت مجبور است متن پیام را parse کند — که با اولین تغییر متن می‌شکند.

فاز ۲ این سه شکاف را پر می‌کند: مرز HTTP، اعتبارسنجی ورودی در مرز، و قرارداد خطای پایدار.

## ۳. چه مشکلی را حل می‌کند؟

سه مشکل واقعی که در نبود این لایه پیش می‌آید:

1. **نشت منطق به کنترلر:** کنترلر شروع می‌کند به بررسی «حساب وجود دارد؟ موجودی کافی است؟» و کم‌کم قواعد دامنه در دو جا تکرار می‌شوند. راه‌حل: کنترلر فقط سه کار می‌کند — اعتبارسنجی شکل، صدا زدن Use Case، نگاشت نتیجه به HTTP.
2. **قرارداد خطای ناپایدار:** یک endpoint `400` با بدنه‌ی متنی برمی‌گرداند، دیگری `ProblemDetails` بدون کد، سومی استثنا. کلاینت نمی‌تواند رفتار یکسان داشته باشد. راه‌حل: نگاشت **یک‌جا** از `ErrorType` به status code و افزودن `code` پایدار به همه‌ی خطاها.
3. **انتقال تکراری (idempotency):** شبکه قطع می‌شود، کلاینت دوباره تلاش می‌کند و پول دو بار جابه‌جا می‌شود. راه‌حل: هدر `Idempotency-Key` و بازگرداندن همان انتقال قبلی.

## ۴. چگونه در داخل کار می‌کند؟

### ۴.۱. pipeline این پروژه، به ترتیب

```csharp
var app = builder.Build();

app.UseExceptionHandler();      // ۱) هر استثنای مدیریت‌نشده → 500 استاندارد + لاگ

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();           // ۲) فقط در Development: /openapi/v1.json
}

app.UseHttpsRedirection();      // ۳) هدایت HTTP به HTTPS
app.MapControllers();           // ۴) مسیریابی attribute-based به کنترلرها

app.Run();
```

ترتیب مهم است: `UseExceptionHandler` باید **اولین** middleware باشد تا خطای middlewareهای بعدی را هم بگیرد.

### ۴.۲. `[ApiController]` چه کارهایی را خودکار می‌کند؟

- **binding خودکار** پارامترهای پیچیده از بدنه (`[FromBody]` ضمنی) و ساده از route/query؛
- **اعتبارسنجی خودکار** با DataAnnotations و اتصال شکست اعتبارسنجی به `ModelState`؛
- **پاسخ خودکار 400** وقتی `ModelState` نامعتبر است — بدون اینکه در متد بنویسیم `if (!ModelState.IsValid)`؛
- استنتاج محل پارامتر و پاسخ‌های problem+json.

نکته‌ی کلیدی: اعتبارسنجی **شکل** درخواست (fsh) کار مرز است؛ اعتبارسنجی **قاعده‌ی کسب‌وکار** کار دامنه است. «ایمیل خالی است» → 400 از مرز؛ «ایمیل تکراری است» → 409 از Application.

### ۴.۳. اعتبارسنجی روی recordهای Contracts

DTOها `record` با primary constructor هستند و attributeها مستقیم روی پارامتر می‌نشینند:

```csharp
public sealed record OpenAccountRequest(
    [property: Required] Guid CustomerId,
    [property: StringLength(AccountNumber.Length, MinimumLength = AccountNumber.Length)]
    string? AccountNumber,
    [property: Required] string? Currency);
```

`[property: ...]` لازم است چون attribute به پارامتر سازنده اعمال می‌شود اما ASP.NET Core مقدار را روی property می‌خواند.

### ۴.۴. نگاشت `Result` به HTTP — فقط یک نقطه

`ErrorType` در دامنه، بدون هیچ دانشی از HTTP، فقط «جنس» خطا را می‌گوید:

| `ErrorType` | HTTP status | مثال |
|---|---|---|
| `Validation` | 400 Bad Request | `Account.InsufficientFunds`، `Money.NegativeAmount` |
| `NotFound` | 404 Not Found | `Account.NotFound`، `Customer.NotFound` |
| `Conflict` | 409 Conflict | `Customer.EmailAlreadyExists`، `Account.AlreadyFrozen`، `Account.CloseRequiresZeroBalance` |
| `Forbidden` | 403 Forbidden | (فاز ۶: دسترسی به حساب دیگری) |
| سایر | 500 Internal Server Error | حالت پیش‌بینی‌نشده |

```csharp
public static int StatusFor(ErrorType type) => type switch
{
    ErrorType.Validation => StatusCodes.Status400BadRequest,
    ErrorType.NotFound   => StatusCodes.Status404NotFound,
    ErrorType.Conflict   => StatusCodes.Status409Conflict,
    ErrorType.Forbidden  => StatusCodes.Status403Forbidden,
    _                    => StatusCodes.Status500InternalServerError
};
```

سپس در کنترلر:

```csharp
if (result.IsFailure)
{
    return result.ToProblem(HttpContext);   // ObjectResult با content-type: application/problem+json
}
```

بدنه‌ی خطا همیشه این شکل است:

```json
{
  "type": "https://httpstatuses.io/409",
  "title": "Conflict",
  "status": 409,
  "detail": "Only an account with zero balance can be closed.",
  "instance": "/api/accounts/…",
  "code": "Account.CloseRequiresZeroBalance",
  "traceId": "00-…"
}
```

`code` برای تصمیم‌گیری ماشین است (پایدار، تغییرناپذیر)؛ `detail` برای انسان. کلاینت هرگز نباید روی متن `detail` تکیه کند.

خطای اعتبارسنجی مدل، شکل `ValidationProblemDetails` را دارد و همان `code: "Request.Invalid"` و `traceId` را اضافه می‌کند — یعنی همه‌ی خطاها، فارغ از منبع، یک خانواده‌اند.

### ۴.۵. آخرین سد: `IExceptionHandler`

```csharp
public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        logger.LogError(exception, "Unhandled exception for {Method} {Path}", …);
        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext { … });
    }
}
```

استثنا در لاگ کامل ثبت می‌شود، اما کلاینت فقط `code: "Server.Unexpected"` و `traceId` می‌گیرد. این جدایی، هم امنیت است (نشت stack trace ممنوع) و هم قابلیت پشتیبانی (traceId پل بین گزارش کاربر و لاگ است).

### ۴.۶. idempotency در انتقال وجه

```csharp
var normalizedKey = idempotencyKey?.Trim();
if (!string.IsNullOrEmpty(normalizedKey))
{
    var replay = await transfers.FindByIdempotencyKeyAsync(normalizedKey, ct);
    if (replay is not null) return Result.Success(replay);   // همان انتقال قبلی
}
```

سه نکته:

- کلید از هدر `Idempotency-Key` می‌آید، نه از بدنه؛ اینطور منطق انتقال و منطق تکرار جدا می‌مانند.
- نبود کلید خطای `Transfer.IdempotencyKeyRequired` می‌دهد (400) — برای عملیات مالی، اختیاری‌بودن idempotency اشتباه است.
- پاسخ تکرار، همان `201 Created` با همان `Location` و همان `id` است؛ کلاینت رفتار یکسان می‌بیند.

در فاز ۳ همین بررسی باید داخل تراکنش و با یک ایندکس یکتا روی `IdempotencyKey` انجام شود؛ در غیر این صورت دو درخواست هم‌زمان با یک کلید، هر دو از بررسی رد می‌شوند (race condition).

### ۴.۷. OpenAPI

```csharp
builder.Services.AddOpenApi(options =>
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Info.Title = "FinancialOperations API";
        document.Info.Version = "v1";
        …
    }));
```

- مسیر سند: `/openapi/v1.json`، فقط در Development.
- `[ProducesResponseType]` روی هر اکشن، status و شکل پاسخ را در سند می‌آورد؛ بدون آن، کلاینت تولیدشده نمی‌داند 409 چه بدنه‌ای دارد.
- پاسخ‌های خطا از نوع `ProblemDetails` / `ValidationProblemDetails` اعلام می‌شوند تا قرارداد در سند دیده شود.

### ۴.۸. جریان یک درخواست انتقال، از دید API

```
POST /api/transfers  (header: Idempotency-Key)
  → [ApiController] binding + validation  ── نامعتبر → 400 Request.Invalid
  → TransfersController.Create
      → TransferService.CreateAsync
          → idempotency replay?        ── بله → 201 همان انتقال
          → حساب مبدأ/مقصد موجود؟      ── نه  → 404 Account.NotFound
          → Money.Create (ارز مبدأ)    ── نه  → 400 Money.*
          → Debit → Credit (با جبران)  ── نه  → 400/409 دامنه
          → Transfer.Complete (دفتر)
      → CreatedAtRoute("GetTransferById")
  → 201 + Location: /api/transfers/{id}
```

## ۵. چه جایگزین‌هایی وجود دارد؟

| گزینه | مزیت | چرا انتخاب نشد |
|---|---|---|
| **Minimal API** | کد کمتر، شروع سریع، مناسب سرویس‌های کوچک | برای ۲۰+ endpoint با نگاشت خطای مشترک، گروه‌بندی و فیلترها، کنترلر خواناتر و برای مصاحبه‌ی enterprise آشناتر است |
| **gRPC** | قرارداد قوی، کارایی بالا | برای API عمومی و کلاینت Blazor/MAUI در این پروژه، REST + JSON ساده‌تر و قابل‌مشاهده‌تر است |
| **GraphQL** | انعطاف کلاینت | عملیات مالی، mutation صریح و status code صریح می‌خواهد؛ پیچیدگی اضافی بدون فایده |
| **FluentValidation** | قواعد پیچیده و خوانا | برای اعتبارسنجی شکل، DataAnnotations کافی است؛ FluentValidation در فاز ۵ کنار CQRS ارزیابی می‌شود |
| **`ProblemDetails` دستی در هر اکشن** | کنترل کامل | تکرار و واگرایی؛ نگاشت متمرکز بهتر است |

## ۶. مزایا و معایب

**مزایا**

- مرز HTTP نازک و تست‌پذیر؛ Use Case بدون میزبان هم قابل تست است.
- قرارداد خطای واحد: یک `code` پایدار برای هر خطا در همه‌ی endpointها.
- idempotency واقعی برای عملیات مالی.
- سند OpenAPI به‌عنوان قرارداد قابل review در Git.

**معایب / هزینه‌ها**

- کنترلر + DTO + mapping، کد boilerplate بیشتری از Minimal API دارد.
- DataAnnotations فقط قواعد ساده را پوشش می‌دهد؛ قواعد شرطی به کد نیاز دارند.
- Problem Details شکل ثابتی دارد ولی کلاینت‌های قدیمی ممکن است انتظار بدنه‌ی ساده داشته باشند.
- OpenAPI در Development فعال است؛ برای انتشار عمومی باید یا بسته شود یا محافظت شود.

## ۷. در این پروژه چگونه پیاده شده است؟

1. **Composition root:** `Program.cs` تنها جایی است که `AddControllers`، `AddProblemDetails`، `AddExceptionHandler`، `AddApplication`، `AddInfrastructure` و `AddOpenApi` صدا زده می‌شوند.
2. **کنترلرهای نازک:** سه کنترلر (`Customers`, `Accounts`, `Transfers`) فقط bind، صدا زدن سرویس، و نگاشت نتیجه انجام می‌دهند. هیچ `if (balance < amount)` در کنترلر نیست.
3. **Application بی‌خبر از HTTP:** `CustomerService`/`AccountService`/`TransferService` ورودی خام می‌گیرند و `Result<T>` برمی‌گردانند.
4. **نگاشت متمرکز:** `ApiProblemDetails` تنها جایی است که `ErrorType` به status code تبدیل می‌شود.
5. **Contracts مستقل:** DTOها در `FinancialOperations.Contracts` هستند و به `Domain` وابسته نیستند؛ نگاشت دامنه → DTO در `ApiMappings` (لایه‌ی API) انجام می‌شود.
6. **مخزن‌های درون‌حافظه‌ای:** `InMemoryCustomerRepository` و همکارانش در `Infrastructure` به‌عنوان placeholder فاز ۲ ثبت شده‌اند تا فاز ۳ آن‌ها را با EF Core جایگزین کند، بدون تغییر یک خط از Application.

### دو اشتباهی که در همین فاز واقعاً رخ داد

1. **نام مسیر تکراری:** ASP.NET Core نام routeها را در یک جدول **سراسری** نگه می‌دارد. استفاده از `nameof(GetById)` در سه کنترلر باعث خطای زمان راه‌اندازی می‌شود. راه‌حل: `RouteNames` با نام منبع‌محور (`GetAccountById`, `GetCustomerById`, `GetTransferById`).
2. **قرارداد خطای ناهمگون:** پاسخ پیش‌فرض `[ApiController]` برای مدل نامعتبر، `code` و `traceId` نداشت و با خطاهای دامنه فرق می‌کرد. راه‌حل: `ApiBehaviorOptions.InvalidModelStateResponseFactory` که همان `ApiProblemDetails` را برمی‌گرداند.

## ۸. کدام فایل‌ها و کلاس‌ها آن را نشان می‌دهند؟

| فایل | نقش |
|---|---|
| `src/FinancialOperations.Api/Program.cs` | composition root، pipeline، OpenAPI، پیکربندی اعتبارسنجی |
| `src/FinancialOperations.Api/Controllers/CustomersController.cs` | ثبت/فهرست/دریافت/تعلیق/فعال‌سازی/بستن مشتری |
| `src/FinancialOperations.Api/Controllers/AccountsController.cs` | افتتاح/دریافت/فهرست بر اساس مشتری/واریز/انجماد/فعال‌سازی/بستن |
| `src/FinancialOperations.Api/Controllers/TransfersController.cs` | ایجاد انتقال با `Idempotency-Key`، فهرست، دریافت |
| `src/FinancialOperations.Api/Infrastructure/ApiProblemDetails.cs` | نگاشت `ErrorType` → status، ساخت بدنه‌ی خطا، `InvalidModelState` |
| `src/FinancialOperations.Api/Infrastructure/ResultExtensions.cs` | `Result.ToProblem(HttpContext)` |
| `src/FinancialOperations.Api/Infrastructure/GlobalExceptionHandler.cs` | 500 استاندارد + لاگ کامل + `traceId` |
| `src/FinancialOperations.Api/Infrastructure/RouteNames.cs` | نام routeهای یکتا |
| `src/FinancialOperations.Api/Mappings/ApiMappings.cs` | نگاشت موجودیت دامنه به DTO قراردادی |
| `src/FinancialOperations.Contracts/{Customers,Accounts,Transfers}/*Contracts.cs` | DTOها و DataAnnotations |
| `src/FinancialOperations.Application/**/*Service.cs` | Use Caseهای مستقل از HTTP |
| `src/FinancialOperations.Infrastructure/Persistence/InMemory/*.cs` | مخزن‌های موقت فاز ۲ |
| `src/FinancialOperations.Api/FinancialOperations.Api.http` | نمونه‌ی درخواست‌های قابل اجرا در IDE |

## ۹. اشتباهات رایج

1. **منطق کسب‌وکار در کنترلر:** «اگر منجمد بود خطا بده» در کنترلر یعنی قاعده دو جا تکرار می‌شود. قاعده مال دامنه است.
2. **برگرداندن موجودیت دامنه:** serialize مستقیم `Account` باعث می‌شود تغییر مدل دامنه = شکستن API و حتی نشت فیلدهای داخلی.
3. **`200 OK` برای همه‌ی موفقیت‌ها:** ایجاد منبع باید `201` + `Location` باشد؛ `NoContent` برای تغییر وضعیت بدون بدنه.
4. **متن خطا به‌جای کد:** کلاینت نباید `detail` را parse کند؛ `code` برای ماشین است.
5. **idempotency روی بدنه:** اگر کلید داخل بدنه باشد، خود بدنه باید قبل از بررسی کلید اعتبارسنجی شود؛ هدر تمیزتر است.
6. **اعتماد به بررسی «قبلاً وجود دارد؟» بدون قید یکتایی:** در هم‌زمانی، دو درخواست هر دو رد می‌شوند. بررسی در کد کافی نیست؛ ایندکس یکتا لازم است (فاز ۳).
7. **فراموش‌کردن `CancellationToken`:** در بار بالا، درخواست رهاشده تا آخر به دیتابیس فشار می‌آورد.
8. **`UseExceptionHandler` بعد از `MapControllers`:** خطاهای endpoint گرفته نمی‌شوند.
9. **فعال‌گذاشتن OpenAPI در Production بدون محافظت:** سطح حمله و اطلاعات ساختاری اضافه می‌شود.

## ۱۰. سؤالات مصاحبه

1. تفاوت middleware و filter در ASP.NET Core چیست؟ کدام برای چه کاری مناسب است؟
2. `[ApiController]` دقیقاً چه رفتارهایی را فعال می‌کند؟
3. Problem Details چیست و چرا از بدنه‌ی خطای اختصاصی بهتر است؟
4. چگونه خطاهای دامنه را به status code نگاشت می‌کنید بدون اینکه دامنه از HTTP بداند؟
5. idempotency را چطور پیاده می‌کنید؟ چرا بررسی در حافظه کافی نیست؟
6. چه زمانی `400` و چه زمانی `409` برمی‌گردانید؟ مثال مالی بزنید.
7. چرا کنترلر نازک بهتر از Minimal API برای این پروژه بود؟ (و کِی برعکس؟)
8. چگونه جلوی نشت stack trace و پیام داخلی به کلاینت را می‌گیرید؟
9. `ValidationProblemDetails` چه تفاوتی با `ProblemDetails` دارد؟
10. چطور تضمین می‌کنید پاسخ یک endpoint در نسخه‌های بعدی نشکند؟

## ۱۱. پاسخ‌های نمونه و تمرین‌های عملی

**پاسخ نمونه ۱:** middleware در سطح pipeline و برای کارهای عرضی (خطا، لاگ، احراز هویت) است؛ filter داخل چرخه‌ی اجرای اکشن و به context مدل/اکشن دسترسی دارد. اعتبارسنجی مدل، filter است؛ مدیریت استثنا، middleware.

**پاسخ نمونه ۳:** RFC 9457 یک شکل استاندارد (`type`, `title`, `status`, `detail`, `instance` + extension) برای خطاست؛ ابزارها و کلاینت‌ها آن را می‌شناسند و با extensionهایی مثل `code` و `traceId` هم ماشین‌خوان و هم قابل پیگیری می‌شود.

**پاسخ نمونه ۵:** کلید یکتا از کلاینت (هدر)، ذخیره‌ی انتقال همراه کلید، بازگرداندن رکورد موجود در تکرار. در حافظه کافی نیست چون با restart از بین می‌رود و در چند نمونه (instance) مشترک نیست؛ راه‌حل: ایندکس یکتا در پایگاه‌داده + تراکنش.

**پاسخ نمونه ۶:** `400` وقتی درخواست از نظر قواعد ورودی/دامنه بی‌معناست (موجودی ناکافی، مبلغ منفی)؛ `409` وقتی درخواست معتبر است اما با وضعیت فعلی منبع تعارض دارد (ایمیل تکراری، حساب از قبل منجمد، بستن حساب با موجودی غیرصفر).

**تمرین‌ها**

1. برای `POST /api/transfers` کلید idempotency را اجباری کنید (اگر امروز اجباری نیست، رفتار فعلی را بررسی و تصمیم را مستند کنید) و تستی بنویسید که تکرار همان کلید، موجودی را تغییر ندهد.
2. یک فیلتر یا Behavior اضافه کنید که `Idempotency-Key` نامعتبر (طول > ۱۲۸ یا خالی) را قبل از رسیدن به سرویس با 400 رد کند.
3. `GET /api/accounts/{id}/statement` را طراحی کنید: کدام DTO، کدام status، و صفحه‌بندی چگونه در OpenAPI توصیف می‌شود؟
4. یک `ProducesResponseType` جاافتاده پیدا کنید و توضیح دهید نبودش چه اثری روی کلاینت تولیدشده دارد.
5. سناریوی «دو درخواست هم‌زمان با یک Idempotency-Key» را بنویسید و مشخص کنید فاز ۳ با چه مکانیزمی (ایندکس یکتا + تراکنش) آن را حل می‌کند.
