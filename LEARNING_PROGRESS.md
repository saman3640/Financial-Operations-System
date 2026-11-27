# LEARNING_PROGRESS

دفتر پیشرفت پروژه‌ی آموزشی `FinancialOperations`. هر فاز فقط وقتی «تمام» است که build موفق، تست‌های لازم سبز، مستندات به‌روز، و قابلیت اجرا/توضیح توسط توسعه‌دهنده وجود داشته باشد.

## جدول فازها

| فاز | عنوان | وضعیت | Build | Tests | مستندات |
|---|---|---|---|---|---|
| ۰ | برنامه‌ریزی، معماری، ساختار راه‌حل | ✅ تمام‌شده | ✅ | — (تا فاز ۱ تستی وجود ندارد) | ✅ |
| ۱ | مبانی C#/.NET، مدل دامنه، Money، تست واحد | ⏳ در انتظار تأیید | — | — | — |
| ۲ | ASP.NET Core Web API، اعتبارسنجی، Problem Details، OpenAPI | ⏳ | — | — | — |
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

## تصمیم‌ها و فرض‌های باز (Assumptions)

| # | فرض | اثر |
|---|---|---|
| A1 | دامنه فقط انتقال بین حساب‌های داخلی با ارز یکسان است | Invariant «ارز یکسان» فعال؛ تبدیل ارز خارج از دامنه |
| A2 | `AvailableBalance` فعلاً برابر `Balance` است (Hold در فاز بعد) | مدل موجودی دو فیلد ولی یک منبع تغییر |
| A3 | احراز هویت با JWT برای API و cookie/session برای Blazor در فاز ۶ تصمیم نهایی می‌شود | بر طراحی endpoint و CSRF اثر دارد |
| A4 | SQL Server نسخه‌ی 2019+ فرض شده | استفاده از `rowversion`، ایندکس‌های filtered |
| A5 | Kafka/Elasticsearch/Nexus اختیاری‌اند و در مسیر اصلی نیستند | فازهای ۸ و ۹ بدون آن‌ها کامل‌شدنی‌اند |
| A6 | قالب راه‌حل `.sln` کلاسیک انتخاب شد (SDK 10 به‌صورت پیش‌فرض `.slnx` می‌سازد) | سازگاری با ابزارهای CI و نسخه‌های قدیمی‌تر؛ در صورت نیاز به `.slnx` یک ADR کوچک اضافه می‌شود |
