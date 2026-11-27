# FinancialOperations — سیستم آموزشی عملیات و مدیریت تراکنش‌های مالی

یک پروژه‌ی **آموزشی سطح Enterprise** با .NET 10 و C# که یک سیستم شبیه‌سازی‌شده‌ی عملیات مالی (مدیریت مشتری، حساب، انتقال وجه بین حساب‌های داخلی، تاریخچه و ممیزی تراکنش‌ها) را پیاده می‌کند.

> ⚠️ **سلب مسئولیت:** این پروژه فقط شبیه‌سازی آموزشی است. به هیچ شبکه‌ی پرداخت واقعی، بانک یا مؤسسه‌ی مالی متصل نمی‌شود، هیچ وجه واقعی جابه‌جا نمی‌کند و تمام مشتریان، حساب‌ها و تراکنش‌ها داده‌ی ساختگی‌اند.

## دو هدف هم‌زمان

1. **ساخت نرم‌افزار درست:** معماری تمیز، تست‌پذیر، قابل نگهداری و قابل توضیح.
2. **آموزش توسعه‌دهنده:** برای هر موضوع اصلی یک سند آموزشی فارسی در `docs/learning/` نوشته می‌شود که «چرا» و «چطور» را توضیح می‌دهد، نه فقط «چه».

اصل حاکم: پروژه‌ای که توسعه‌دهنده آن را **عمیقاً می‌فهمد**، ارزشمندتر از پروژه‌ای است که فقط چشمگیر به‌نظر می‌رسد.

## وضعیت فعلی

| مورد | وضعیت |
|---|---|
| فاز جاری | **فاز ۲ — ASP.NET Core Web API (تکمیل‌شده، منتظر بازبینی)** |
| ساخت راه‌حل | ✅ ۱۰ پروژه، `dotnet build` موفق — ۰ خطا، ۰ هشدار |
| اجرای API | ✅ ۱۳ endpoint دامنه‌ای + `/openapi/v1.json` |
| امنیت وابستگی‌ها | ✅ `dotnet list package --vulnerable` بدون یافته (ADR-004) |
| تست‌ها | ✅ ۹۷ تست واحد، همه سبز (`dotnet test`) |
| مدل دامنه | ✅ `Money`, `Customer`, `Account`, `Transfer` با خطاهای `Result`-محور |
| مرز HTTP | ✅ کنترلر نازک، اعتبارسنجی DataAnnotations، Problem Details (RFC 9457)، idempotency |
| فاز بعدی | فاز ۳ — EF Core و SQL Server، تراکنش اتمیک (نیازمند تأیید شما) |

جزئیات هر فاز در [`LEARNING_PROGRESS.md`](LEARNING_PROGRESS.md).

## پیش‌نیازهای محیط (نتیجه‌ی بررسی واقعی این ماشین)

| ابزار | یافته |
|---|---|
| .NET SDK | **10.0.301** نصب است (`global.json` روی همین نسخه pin شده) |
| Runtimes | `Microsoft.NETCore.App 10.0.9`، `Microsoft.AspNetCore.App 10.0.9` |
| MAUI workloads | `android`, `ios`, `maccatalyst`, `maui-windows`, `wasm-tools` نصب‌اند (برای فاز ۱۲ اختیاری) |
| Docker | ❌ **نصب نیست** — فاز ۱۰ (کانتینری‌سازی) تا نصب Docker قابل اجرا و تست نیست |
| Git | ✅ مخزن initialize شده و به `origin` (GitHub) متصل و push شده است |
| SQL Server | connection stringها برای `localhost\SQLEXPRESS` (Windows Auth و `sa`) نوشته شده‌اند؛ نمونه هنوز **آزمایش نشده** است |

## ساختار راه‌حل

```
FinancialOperations/
├── src/
│   ├── FinancialOperations.Domain/          # موجودیت‌ها، Value Objectها، قواعد کسب‌وکار
│   ├── FinancialOperations.Application/     # Use Caseها، Command/Query، اعتبارسنجی
│   ├── FinancialOperations.Infrastructure/  # EF Core، SQL Server، RabbitMQ، سرویس‌های خارجی
│   ├── FinancialOperations.Api/             # ASP.NET Core Web API (کنترلرهای نازک)
│   ├── FinancialOperations.Worker/          # Worker Service برای Outbox/مصرف پیام
│   ├── FinancialOperations.Web/             # Blazor Web App
│   └── FinancialOperations.Contracts/       # قراردادهای مشترک API (DTO) بین سرور و کلاینت‌ها
├── tests/
│   ├── FinancialOperations.UnitTests/
│   ├── FinancialOperations.IntegrationTests/
│   └── FinancialOperations.ArchitectureTests/
├── deploy/                                  # docker / monitoring / scripts
├── docs/                                    # architecture / learning / decisions / api / interview
├── FinancialOperations.sln
├── Directory.Build.props                    # تنظیمات مشترک MSBuild
├── global.json                              # pin کردن SDK
└── LEARNING_PROGRESS.md
```

توضیح کامل مسئولیت هر پروژه و قانون جهت وابستگی‌ها: [`docs/architecture/solution-structure.md`](docs/architecture/solution-structure.md).

## اجرا در وضعیت فعلی (فاز ۲)

```bash
# restore + build کل راه‌حل
dotnet build

# اجرای تست‌ها
dotnet test

# اجرای API
dotnet run --project src/FinancialOperations.Api --urls http://127.0.0.1:5293
```

پس از اجرا در محیط Development:

- `/openapi/v1.json` — سند OpenAPI 3.1
- `/api/customers`, `/api/accounts`, `/api/transfers` — endpointهای دامنه‌ای

نمونه‌ی کامل درخواست‌ها در `src/FinancialOperations.Api/FinancialOperations.Api.http` است. همه‌ی خطاها `application/problem+json` با `code` و `traceId` هستند.

انتقال وجه نیاز به هدر `Idempotency-Key` دارد؛ تکرار همان کلید، پول را دوباره جابه‌جا نمی‌کند و همان انتقال قبلی را برمی‌گرداند.

**Connection Stringها** (برای فاز ۳؛ ابتدا متغیر محیطی `ConnectionStrings__Default` را بررسی کنید):

- `appsettings.json` → `Default`: Windows Authentication روی `localhost\SQLEXPRESS`
- `appsettings.Development.json` → `SqlLogin`: ورود با کاربر `sa` (فقط نمونه‌ی آموزشی؛ در محیط واقعی از User Secrets / env var استفاده کنید)

## فازها

| فاز | موضوع | وضعیت |
|---|---|---|
| ۰ | برنامه‌ریزی، معماری، مستندات اولیه | ✅ |
| ۱ | مبانی C#/.NET، مدل دامنه، Money، تست واحد دامنه | ✅ |
| ۲ | ASP.NET Core Web API، اعتبارسنجی، Problem Details، OpenAPI | ✅ |
| ۳ | SQL Server و EF Core، مهاجرت‌ها، اتمیک بودن انتقال | ⏳ |
| ۴ | Clean Architecture و DDD، مرز Aggregateها، Domain Event | ⏳ |
| ۵ | CQRS و Mediator (با بررسی لایسنس MediatR) | ⏳ |
| ۶ | احراز هویت/مجوزدهی، نقش‌ها، Policy، امنیت | ⏳ |
| ۷ | تست‌های یکپارچگی، همزمانی، مجوزدهی | ⏳ |
| ۸ | RabbitMQ، Outbox، Worker، Retry و DLQ | ⏳ |
| ۹ | Observability: OpenTelemetry، Prometheus، Grafana | ⏳ |
| ۱۰ | Docker، Compose، GitLab CI/CD | ⏳ (نیازمند Docker) |
| ۱۱ | رابط کاربری Blazor | ⏳ |
| ۱۲ | MAUI Blazor Hybrid (اختیاری) | ⏳ |

## مستندات

- [`docs/architecture/system-overview.md`](docs/architecture/system-overview.md) — نمای کلی سیستم و جریان‌های اصلی
- [`docs/architecture/domain-model.md`](docs/architecture/domain-model.md) — مدل دامنه، Aggregateها، Invariantها
- [`docs/architecture/solution-structure.md`](docs/architecture/solution-structure.md) — ساختار و قوانین وابستگی
- `docs/decisions/` — Architecture Decision Recordها
- `docs/learning/` — اسناد آموزشی فارسی (به‌ازای هر موضوع)
- `docs/interview/` — آماده‌سازی مصاحبه (از فاز ۱ به بعد تکمیل می‌شود)

## محدودیت‌های شناخته‌شده

- Docker روی این ماشین نصب نیست؛ کانتینری‌سازی و بخشی از observability قابل اجرا/تست نیست.
- مخزن‌های داده درون‌حافظه‌ای‌اند (placeholder فاز ۲)؛ داده با restart از بین می‌رود و idempotency در هم‌زمانی کامل نیست.
- احراز هویت و مجوزدهی وجود ندارد؛ API فعلاً باید فقط محلی اجرا شود (فاز ۶).
- رمز `sa` در `appsettings.Development.json` یک نمونه‌ی آموزشی است و برای محیط واقعی مناسب نیست.
- اجرای HTTP-only با هشدار بی‌خطر `Failed to determine the https port for redirect` همراه است (به‌دلیل فعال بودن `UseHttpsRedirection`).
- قالب `.sln` کلاسیک به‌جای `.slnx` پیش‌فرض SDK 10 استفاده شده تا سازگاری ابزارها حفظ شود.
- نگاشت دامنه به EF Core و کنترل هم‌زمانی (`RowVersion`) هنوز پیاده نشده است؛ در فاز ۳ اضافه می‌شود.
- پشتیبانی واقعی SQL Server (نسخه/نمونه) هنوز تأیید نشده است.
- لایسنس MediatR باید در فاز ۵ بررسی شود؛ در صورت نامناسب بودن، یک انتزاع کوچک mediator داخلی با مستندسازی جایگزین می‌شود.
- Kafka، Elasticsearch و Nexus به‌عنوان افزونه‌های اختیاری در نظر گرفته شده‌اند، نه بخش اصلی.
