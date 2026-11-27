# LEARNING_PROGRESS

دفتر پیشرفت پروژه‌ی آموزشی `FinancialOperations`. هر فاز فقط وقتی «تمام» است که build موفق، تست‌های لازم سبز، مستندات به‌روز، و قابلیت اجرا/توضیح توسط توسعه‌دهنده وجود داشته باشد.

## جدول فازها

| فاز | عنوان | وضعیت | Build | Tests | مستندات |
|---|---|---|---|---|---|
| ۰ | برنامه‌ریزی، معماری، ساختار راه‌حل | ✅ تمام‌شده | ✅ | — (تا فاز ۱ تستی وجود ندارد) | ✅ |
| ۱ | مبانی C#/.NET، مدل دامنه، Money، تست واحد | ✅ تمام‌شده | ✅ ۰ خطا / ۰ هشدار | ✅ ۹۷ تست سبز | ✅ |
| ۲ | ASP.NET Core Web API، اعتبارسنجی، Problem Details، OpenAPI | ✅ تمام‌شده (منتظر بازبینی) | ✅ ۰ خطا / ۰ هشدار | ✅ ۹۷ تست سبز | ✅ |
| ۳ | SQL Server + EF Core، مهاجرت‌ها، اتمیک بودن انتقال | ⏳ | — | — | — |
| ۴ | Clean Architecture و DDD، مرز Aggregate، Domain Event | ⏳ | — | — | — |
| ۵ | CQRS و Mediator (با بررسی لایسنس) | ⏳ | — | — | — |
| ۶ | احراز هویت/مجوزدهی، Policy، امنیت | ⏳ | — | — | — |
| ۷ | تست یکپارچگی، همزمانی، مجوزدهی، معماری | ⏳ | — | — | — |
| ۸ | RabbitMQ، Outbox، Worker، Retry/DLQ | ⏳ | — | — | — |
| ۹ | OpenTelemetry، Prometheus، Grafana | ⏳ | — | — | — |
| ۱۰ | Docker، Compose، GitLab CI/CD | ⛔ مسدود (Docker نصب نیست) | — | — | — |
| ۱۱ | Blazor UI | ⏳ | — | — | — |
| ۱۲ | MAUI Blazor Hybrid (اختیاری) | ⏳ | — | — | — |

## فاز ۰ — گزارش تکمیل

**چه چیزی پیاده شد**

- راه‌حل `FinancialOperations.sln` (قالب کلاسیک `.sln`، نه `.slnx` پیش‌فرض SDK 10) با ۱۰ پروژه (۷ در `src`، ۳ در `tests`) و گراف وابستگی یک‌طرفه.
- پین امنیتی `Microsoft.OpenApi 2.13.1` برای رفع هشدار high-severity `NU1903` (ADR-004).
- `global.json` (pin روی SDK 10.0.301)، `Directory.Build.props` (nullable، LangVersion، تحلیل کد)، `.editorconfig`، `.gitignore`.
- ساختار پوشه‌های `deploy/` و `docs/`.
- حذف endpoint نمونه‌ی `weatherforecast` از API؛ `Program.cs` فقط host + OpenAPI را سیم‌کشی می‌کند.

**مستندات**

- `README.md`، `docs/architecture/system-overview.md`، `docs/architecture/domain-model.md`، `docs/architecture/solution-structure.md`.
- `docs/decisions/ADR-001-modular-monolith.md`، `ADR-002-sql-server-system-of-record.md`، `ADR-003-mediator-abstraction.md`.
- `docs/learning/01-clean-architecture.md`، `docs/learning/02-domain-modeling-ddd.md`.

**مفاهیم آموخته‌شده (در سطح طراحی)**

- جهت وابستگی در Clean Architecture و دلیل جدا بودن `Contracts`.
- تفاوت Entity / Value Object / Aggregate Root و معیار «موجودیت نساز مگر رفتاری داشته باشد».
- مرز تراکنش مالی و اینکه رویداد باید **بعد از** commit منتشر شود.
- چرا Modular Monolith قبل از Microservices انتخاب درست‌تری برای این پروژه است.

**دستورات**

```bash
dotnet build
dotnet run --project src/FinancialOperations.Api   # فقط host و /openapi/v1.json
```

**نتیجه‌ی build:** موفق — ۱۰ پروژه، **۰ خطا، ۰ هشدار** (`dotnet build`، exit code = 0). پیش از پین امنیتی، ۶ هشدار `NU1903` وجود داشت که با ADR-004 برداشته شد.

**بررسی اجرا (Smoke test):**

```bash
dotnet run --project src/FinancialOperations.Api --urls http://127.0.0.1:5293
get /openapi/v1.json  →  200 OK  (OpenAPI 3.1.1، paths خالی چون هنوز endpoint دامنه‌ای وجود ندارد)
```

هشدار بی‌خطر هنگام اجرای HTTP-only: `Failed to determine the https port for redirect` (چون `UseHttpsRedirection` فعال است و پروفایل `http` بدون پورت https اجرا می‌شود). در فاز ۶ با پیکربندی https/کوکی حل می‌شود.

**نتیجه‌ی تست:** تستی اجرا نشد؛ تا فاز ۱ هیچ تست واقعی وجود ندارد (پروژه‌های تست فقط اسکلت‌اند).

**محدودیت‌های شناخته‌شده**

- Docker نصب نیست ⇒ فاز ۱۰ مسدود است؛ Compose/Observability کامل قابل اجرا نیست.
- Git initialize نشده ⇒ طبق قاعده‌ی پروژه هیچ commit ساخته نشد.
- نمونه‌ی SQL Server محلی تأیید نشده ⇒ فاز ۳ ممکن است به نصب/کانتینر نیاز داشته باشد.
- لایسنس MediatR تا فاز ۵ حل نشده است (ADR-003 پیشنهادی).
- پروژه‌ی `Web` هنوز قالب خام Blazor است (صفحات نمونه) و در فاز ۱۱ جایگزین می‌شود.

**پرسش‌هایی که توسعه‌دهنده باید بتواند پاسخ دهد**

1. چرا `Domain` هیچ وابستگی ندارد و چه چیزی را از این جدایی به‌دست می‌آوریم؟
2. چرا `Web` به `Domain` دسترسی ندارد و فقط `Contracts` را می‌بیند؟
3. چرا `Account` فرزند `Customer` نیست؟
4. چرا رویداد انتقال نباید داخل تراکنش پایگاه‌داده منتشر شود؟
5. اگر بروکر پیام از کار بیفتد، انتقال مالی چه می‌شود؟ (پاسخ: Outbox)
6. چرا `Transaction` (سطر دفتر) تغییرناپذیر است و برگشت چگونه انجام می‌شود؟
7. چرا `AvailableBalance` جدا از `Balance` مدل شده است؟

**تمرین‌های پیشنهادی**

1. یک ADR دیگر بنویسید: «چرا Repository جنریک نداریم/داریم» و استدلال خودتان را ثبت کنید.
2. برای `Money` سه سناریوی شکست بنویسید (ارز متفاوت، مبلغ منفی، سرریز) و مشخص کنید Invariant کدام لایه است.
3. با مایکروسافت‌داکس، تفاوت optimistic concurrency و `UPDLOCK` را در SQL Server مستند کنید.
4. یک ماژول فرضی `Fees` طراحی کنید؛ مشخص کنید Aggregate جدید لازم است یا Policy.

**فاز بعدی:** فاز ۱ — مدل دامنه‌ی واقعی (Customer/Account/Transfer/Money)، تست واحد دامنه. **نیازمند تأیید توسعه‌دهنده.**

## فاز ۱ — گزارش تکمیل

**چه چیزی پیاده شد**

- `Money` (VO) بر پایه‌ی `decimal`: مبلغ نامنفی، حداکثر ۴ رقم اعشار (`decimal(19,4)`)، ارز اجباری، `Add`/`Subtract` با بررسی ارز یکسان.
- `Currency` به‌صورت enum بسته (`Irr`, `Usd`, `Eur`)؛ ارز پیش‌فرض `IRR`.
- `Result` و `Result<T>` + `Error` (با `Code` پایدار و `ErrorType`) به‌جای استثنا برای قواعد کسب‌وکار.
- VOهای `Email` (نرمال‌سازی + اعتبارسنجی)، `PersonName`، `AccountNumber` (IR + ۲۲ رقم)، `TransferReference` (خوانا و یکتا).
- `Customer` (Aggregate Root): `Register`/`Suspend`/`Activate`/`Close` با انتقال وضعیت کنترل‌شده.
- `Account` (Aggregate Root): `Open`/`Debit`/`Credit`/`Freeze`/`Activate`/`Close`؛ بدون هیچ setter عمومی روی موجودی؛ موجودی قابل‌استفاده جدا نگه داشته می‌شود.
- `Transfer` (Aggregate Root): `Create` (مبلغ > ۰، مبدأ ≠ مقصد، کلید idempotency)، `Complete` (ثبت دو سطر دفتر بدهکار/بستانکار با `BalanceAfter`)، `Fail`، `MarkReversed`؛ سطرهای دفتر از بیرون قابل تغییر نیستند.
- `Transaction` (سطر دفتر، تغییرناپذیر) با `LedgerDirection`.

**قواعد دامنه‌ی اجراشده (Invariantها)**

| Invariant | اجرا در | کد خطا |
|---|---|---|
| مبلغ پول ≥ ۰ | `Money.Create` | `Money.NegativeAmount` |
| حداکثر ۴ رقم اعشار / سقف `decimal(19,4)` | `Money.Create` | `Money.TooManyDecimals` / `Money.AmountTooLarge` |
| جمع/تفریق فقط با ارز یکسان | `Money.Add`/`Subtract` | `Money.DifferentCurrency` |
| مبلغ انتقال > ۰ | `Transfer.Create` | `Transfer.AmountMustBePositive` |
| مبدأ ≠ مقصد | `Transfer.Create` | `Transfer.SameAccount` |
| موجودی قابل‌استفاده کافی | `Account.Debit` | `Account.InsufficientFunds` |
| عملیات فقط روی حساب فعال | `Account.Debit`/`Credit` | `Account.NotActive` |
| ارز حساب = ارز مبلغ | `Account.Debit`/`Credit` | `Account.CurrencyMismatch` |
| بستن حساب فقط با موجودی صفر | `Account.Close` | `Account.CloseRequiresZeroBalance` |
| انجماد حساب فقط از وضعیت فعال | `Account.Freeze` | `Account.AlreadyFrozen` / `Account.NotActive` |
| دلیل شکست انتقال حداکثر طول مجاز | `Transfer.Fail` | `Transfer.ReasonTooLong` |
| برگشت با شناسه‌ی انتقال جبرانیِ متفاوت | `Transfer.MarkReversed` | `Transfer.ReversalTransferIdRequired` |
| دفتر دوطرفه: دو سطر هم‌ارز با مبلغ انتقال | `Transfer.Complete` | `Transfer.*` |
| انتقال تکمیل‌شده فقط با انتقال جبرانی اصلاح می‌شود | `Transfer.MarkReversed` | `Transfer.NotCompleted` |

**مستندات**

- `docs/learning/03-csharp-advanced.md` — record، nullable، `Result` در برابر استثنا، `async`/`CancellationToken`، زمان و `DateTimeOffset`.
- `docs/learning/04-money-value-object.md` — چرا `decimal`، معنی `decimal(19,4)`، سیاست ردکردن گردکردن، ارز داخل پول.
- `docs/learning/README.md` — لینک‌های فاز ۱ فعال شد.

**دستورات**

```bash
dotnet build                                   # کل راه‌حل
dotnet test                                    # ۹۴ تست واحد دامنه
dotnet test --filter "FullyQualifiedName~AccountTests"
```

**نتیجه‌ی build:** موفق — ۱۰ پروژه، **۰ خطا، ۰ هشدار**.

**نتیجه‌ی تست:** `Passed! - Failed: 0, Passed: 94, Skipped: 0, Total: 94` (پروژه‌ی `FinancialOperations.UnitTests`).

**پوشش تست**

| فایل | موضوع |
|---|---|
| `MoneyTests` | دقت، منفی، سرریز، ارز، جمع/تفریق |
| `EmailTests` | نرمال‌سازی و فرمت‌های نامعتبر |
| `PersonNameTests` | trim، خالی، طول |
| `AccountNumberTests` | پیشوند، طول، کاراکتر، نرمال‌سازی |
| `CustomerTests` | چرخه‌ی وضعیت مشتری |
| `AccountTests` | موجودی، ارز، وضعیت، بستن حساب |
| `TransferTests` | ایجاد، تکمیل، دفتر دوطرفه، شکست، برگشت |
| `TransferReferenceTests` | قالب شناسه‌ی خوانا |

**یادداشت طراحی (تصمیم‌های فاز ۱)**

1. **گردکردن رد می‌شود، نه انجام:** ورودی با بیش از ۴ رقم اعشار خطا می‌گیرد تا مبلغ کاربر بی‌صدا تغییر نکند؛ سیاست گردکردن در صورت نیاز باید مستند و صریح اضافه شود.
2. **مبلغ صفر در `Money` مجاز است، در `Transfer` نه:** صفر یک موجودی معتبر است ولی انتقال صفر معنای کسب‌وکار ندارد؛ قاعده در جای درست خود قرار گرفته است.
3. **`Transfer.Complete` دو حساب را تغییر نمی‌دهد:** موجودی پس از عملیات از Application پاس داده می‌شود؛ هماهنگی برداشت/واریز در یک تراکنش کار Use Case است (فاز ۳). دلیل: `Account` یک Aggregate مستقل با کنترل هم‌زمانی خودش است.
4. **`RowVersion` و نگاشت ORM عمداً در فاز ۱ نیستند:** کنترل هم‌زمانی، موضوع فاز ۳ است و در دامنه به‌صورت مصنوعی شبیه‌سازی نشد.
5. **Domain Eventها هنوز اضافه نشده‌اند:** طبق نقشه‌ی فازها، فاز ۴ است؛ در فاز ۱ فقط رفتار و Invariantها.

**محدودیت‌ها**

- هیچ endpoint دامنه‌ای وجود ندارد؛ دامنه فقط با تست واحد قابل استفاده است (فاز ۲).
- نگاشت EF Core، مهاجرت و کنترل هم‌زمانی واقعی پیاده نشده است (فاز ۳).
- تبدیل ارز، Hold/رزرو موجودی و کارمزد عمداً مدل نشده‌اند (فرض‌های A1/A2).

**پرسش‌هایی که توسعه‌دهنده باید بتواند پاسخ دهد**

1. چرا `Money` هم مبلغ دارد و هم ارز؟ چه باگی را حذف می‌کند؟
2. چرا `Money.Create` ورودی با ۵ رقم اعشار را گرد نمی‌کند و رد می‌کند؟
3. چرا در `Account` هیچ setter عمومی برای `Balance` وجود ندارد؟
4. تفاوت `Pending`, `Completed`, `Failed`, `Reversed` در `Transfer` چیست؟
5. چرا `Transfer.Complete` موجودی‌های بعد از عملیات را از بیرون می‌گیرد؟
6. چرا برگشت، تراکنش جبرانی است و سطر دفتر ویرایش نمی‌شود؟
7. چرا خطاهای کسب‌وکار `Result` هستند و نه استثنا؟

**تمرین‌های پیشنهادی**

1. یک تست برای «انتقال از حساب منجمد» بنویسید؛ کدام لایه باید آن را رد کند و چرا در دامنه‌ی `Transfer` نیست؟
2. `Money` را طوری گسترش دهید که دقت اعشار بر اساس ارز متفاوت باشد (IRR بدون اعشار، USD با ۲ رقم) و تست‌های شکسته را اصلاح کنید.
3. برای `Account.Debit` یک invariant «موجودی قابل‌استفاده ≤ موجودی» اضافه کنید و توضیح دهید امروز چرا همیشه برقرار است.
4. یک مورد خطا (`Error Type`) جدید اضافه کنید و مسیر نگاشت آن به HTTP را در فاز ۲ پیش‌بینی کنید.

**فاز بعدی:** فاز ۲ — ASP.NET Core Web API، اعتبارسنجی ورودی، Problem Details، OpenAPI. **نیازمند تأیید توسعه‌دهنده.**

## فاز ۲ — گزارش تکمیل

**چه چیزی پیاده شد**

- **Contracts** (`Customers/`, `Accounts/`, `Transfers/`): DTOهای `record` با DataAnnotations روی پارامتر primary constructor (`[property: Required]`, `[property: EmailAddress]`, `[property: Range]`, `StringLength`).
- **Application**: پورت‌های `ICustomerRepository` / `IAccountRepository` / `ITransferRepository`، `IClock`، `ApplicationErrors`، و سه Use Case: `CustomerService`، `AccountService`، `TransferService`. Application هیچ وابستگی به ASP.NET Core یا EF Core ندارد.
- **Infrastructure**: `SystemClock`، سه مخزن درون‌حافظه‌ای (placeholder فاز ۲)، `AddInfrastructure()`.
- **Api**: `Program.cs` (composition root)، سه کنترلر نازک، `ApiProblemDetails`، `ResultExtensions.ToProblem`، `GlobalExceptionHandler` (`IExceptionHandler`)، `RouteNames`، `ApiMappings` (دامنه → DTO).
- **OpenAPI** فقط در Development روی `/openapi/v1.json` با عنوان/نسخه/توضیح فارسی.
- **Connection Stringها**: `Default` (Windows Authentication) در `appsettings.json` و `SqlLogin` (کاربر `sa`) در `appsettings.Development.json`، هر دو روی نمونه‌ی `localhost\SQLEXPRESS` — فقط برای dev؛ در فاز ۳ مصرف می‌شوند.

**Endpointها**

| متد | مسیر | نتیجه |
|---|---|---|
| POST | `/api/customers` | 201 + `Location` |
| GET | `/api/customers` | 200 (فهرست) |
| GET | `/api/customers/{id}` | 200 / 404 |
| POST | `/api/customers/{id}/suspend|activate|close` | 200 / 404 / 409 |
| POST | `/api/accounts` | 201 + `Location` |
| GET | `/api/accounts/{id}` | 200 / 404 |
| GET | `/api/customers/{customerId}/accounts` | 200 (فهرست) |
| POST | `/api/accounts/{id}/deposit|freeze|activate|close` | 200 / 400 / 404 / 409 |
| POST | `/api/transfers` (+ هدر `Idempotency-Key`) | 201 / 400 / 404 / 409 |
| GET | `/api/transfers` ، `/api/transfers/{id}` | 200 / 404 |

**نگاشت خطا → HTTP (تنها در `ApiProblemDetails.StatusFor`)**

| `ErrorType` | HTTP | نمونه‌ی `code` |
|---|---|---|
| `Validation` | 400 | `Account.InsufficientFunds`، `Money.NegativeAmount`، `Transfer.IdempotencyKeyRequired` |
| `NotFound` | 404 | `Customer.NotFound`، `Account.NotFound`، `Transfer.NotFound` |
| `Conflict` | 409 | `Customer.EmailAlreadyExists`، `Account.AlreadyFrozen`، `Account.CloseRequiresZeroBalance` |
| `Forbidden` | 403 | (فاز ۶) |
| سایر | 500 | `Server.Unexpected` |

همه‌ی خطاها `application/problem+json` با فیلدهای استاندارد + `code` + `traceId` هستند؛ خطای مدل نامعتبر `ValidationProblemDetails` با `code: "Request.Invalid"` و فهرست `errors` است.

**تصمیم‌های طراحی فاز ۲**

1. **کنترلر نازک، نه Minimal API:** یکسان‌سازی نگاشت خطا و خوانایی برای ۲۰+ endpoint.
2. **idempotency از هدر، اجباری:** نبود هدر → 400؛ تکرار همان کلید → همان انتقال قبلی با 201 (بدون جابه‌جایی دوباره‌ی پول).
3. **ارز از حساب مبدأ گرفته می‌شود:** کلاینت نمی‌تواند ارز حساب را از بدنه عوض کند.
4. **جبران در `TransferService`:** اگر Credit یا Complete شکست بخورد، Debit/Deposit قبلی برگشت داده می‌شود (در فاز ۳ با تراکنش پایگاه‌داده جایگزین می‌شود).
5. **مخزن‌ها Singleton، Use Caseها Scoped:** مخزن‌های درون‌حافظه‌ای باید state را نگه دارند؛ با EF Core در فاز ۳ به Scoped تغییر می‌کنند.
6. **`RouteNames` منبع‌محور:** نام route در ASP.NET Core سراسری است؛ `nameof(GetById)` در چند کنترلر خطای راه‌اندازی می‌دهد.

**مستندات**

- `docs/learning/05-aspnet-core-api.md` — pipeline، `[ApiController]`، DataAnnotations، جدول `ErrorType`→HTTP، idempotency، OpenAPI، دو اشتباه واقعی فاز.
- `docs/learning/README.md` — لینک ۰۵ فعال شد.
- `docs/architecture/solution-structure.md` — DataAnnotations در `Contracts` و مخزن‌های درون‌حافظه‌ای به‌عنوان انحراف موقت ثبت شد.

**دستورات**

```bash
dotnet build
dotnet test
dotnet run --project src/FinancialOperations.Api --urls http://127.0.0.1:5293
# سپس: src/FinancialOperations.Api/FinancialOperations.Api.http یا curl
```

**نتیجه‌ی build:** موفق — ۱۰ پروژه، **۰ خطا، ۰ هشدار**.

**نتیجه‌ی تست:** `Passed! - Failed: 0, Passed: 97, Skipped: 0, Total: 97` (۹۴ تست فاز ۱ + ۳ تست جدید برای کدهای خطای اصلاح‌شده).

**Smoke test واقعی (روی `http://127.0.0.1:5293`)**

| سناریو | نتیجه |
|---|---|
| `GET /openapi/v1.json` | 200، ۱۳ path |
| ثبت مشتری / ایمیل تکراری | 201 / 409 `Customer.EmailAlreadyExists` |
| بدنه‌ی نامعتبر | 400 `Request.Invalid` + `errors` |
| افتتاح حساب / ارز نامعتبر | 201 / 400 `Money.UnsupportedCurrency` |
| واریز ۱٬۰۰۰٬۰۰۰ | 200 |
| انتقال ۲۵۰٬۰۰۰ با کلید | 201 `Completed`، موجودی 750000 / 250000 |
| تکرار همان `Idempotency-Key` | 201، همان `id`، موجودی بدون تغییر |
| موجودی ناکافی | 400 `Account.InsufficientFunds` |
| بدون هدر idempotency | 400 `Transfer.IdempotencyKeyRequired` |
| انجماد / انجماد دوباره | 200 / 409 `Account.AlreadyFrozen` |
| بستن حساب با موجودی | 409 `Account.CloseRequiresZeroBalance` |
| حساب ناموجود | 404 `Account.NotFound` |
| دفتر انتقال | ۲ سطر بدهکار/بستانکار |

**محدودیت‌های فاز ۲**

- مخزن‌ها درون‌حافظه‌ای‌اند: با restart داده از بین می‌رود و بین چند instance مشترک نیست (فاز ۳).
- بررسی idempotency خارج از تراکنش است و در هم‌زمانی کامل نیست؛ ایندکس یکتا روی `IdempotencyKey` در فاز ۳ لازم است.
- جبران دستی در Application جای تراکنش اتمیک پایگاه‌داده را نمی‌گیرد (فاز ۳).
- احراز هویت و مجوزدهی وجود ندارد؛ همه‌ی endpointها باز هستند (فاز ۶) — تا آن زمان API نباید عمومی expose شود.
- نمونه‌ی `localhost\SQLEXPRESS` هنوز تأیید نشده است؛ connection stringها نوشته شده‌اند ولی اتصال آزمایش نشده.
- رمز `sa` در `appsettings.Development.json` فقط نمونه‌ی آموزشی است؛ برای هر محیط واقعی باید از User Secrets / env var / secret store بیاید.

**پرسش‌هایی که توسعه‌دهنده باید بتواند پاسخ دهد**

1. چه چیزی در کنترلر مجاز است و چه چیزی نه؟
2. `[ApiController]` چه کاری خودکار انجام می‌دهد؟
3. چرا `Account.CloseRequiresZeroBalance` بهتر از `Account.InsufficientFunds` است؟ (کد خطا باید بگوید **کدام قاعده** شکست، نه یک علت نزدیک)
4. تفاوت 400، 403، 404 و 409 در این API چیست؟
5. idempotency چرا در عملیات مالی اجباری است و چرا بررسی حافظه‌ای کافی نیست؟
6. Problem Details چه چیزی به کلاینت می‌دهد که یک پیام متنی نمی‌دهد؟
7. چرا نام route باید یکتا و منبع‌محور باشد؟
8. چرا ارز انتقال از حساب مبدأ گرفته می‌شود و نه از بدنه؟
9. اگر `Transfer.Complete` شکست بخورد چه اتفاقی می‌افتد؟ چه چیزی در فاز ۳ عوض می‌شود؟

**تمرین‌های پیشنهادی**

1. تستی بنویسید که بدون `Idempotency-Key` درخواست رد شود و موجودی تغییر نکند.
2. برای `GET /api/transfers` فیلتر `accountId` اضافه کنید و در OpenAPI توصیف کنید.
3. یک endpoint `GET /api/accounts/{id}/statement` طراحی کنید و تصمیم صفحه‌بندی را مستند کنید.
4. یک خطای جدید در دامنه بسازید، `ErrorType` آن را انتخاب کنید و مسیر کامل آن تا status code را دنبال کنید.
5. سناریوی دو درخواست هم‌زمان با یک `Idempotency-Key` را بنویسید و راه‌حل فاز ۳ را پیش‌بینی کنید.

**فاز بعدی:** فاز ۳ — SQL Server و EF Core، مهاجرت‌ها، تراکنش اتمیک انتقال، کنترل هم‌زمانی. **نیازمند تأیید توسعه‌دهنده.**

## تصمیم‌ها و فرض‌های باز (Assumptions)

| # | فرض | اثر |
|---|---|---|
| A1 | دامنه فقط انتقال بین حساب‌های داخلی با ارز یکسان است | Invariant «ارز یکسان» فعال؛ تبدیل ارز خارج از دامنه |
| A2 | `AvailableBalance` فعلاً برابر `Balance` است (Hold در فاز بعد) | مدل موجودی دو فیلد ولی یک منبع تغییر |
| A3 | احراز هویت با JWT برای API و cookie/session برای Blazor در فاز ۶ تصمیم نهایی می‌شود | بر طراحی endpoint و CSRF اثر دارد |
| A4 | SQL Server نسخه‌ی 2019+ فرض شده | استفاده از `rowversion`، ایندکس‌های filtered |
| A5 | Kafka/Elasticsearch/Nexus اختیاری‌اند و در مسیر اصلی نیستند | فازهای ۸ و ۹ بدون آن‌ها کامل‌شدنی‌اند |
| A6 | قالب راه‌حل `.sln` کلاسیک انتخاب شد (SDK 10 به‌صورت پیش‌فرض `.slnx` می‌سازد) | سازگاری با ابزارهای CI و نسخه‌های قدیمی‌تر؛ در صورت نیاز به `.slnx` یک ADR کوچک اضافه می‌شود |
