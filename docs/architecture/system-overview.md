# نمای کلی سیستم (System Overview)

> این سند وضعیت **فاز ۰** را توصیف می‌کند: معماری هدف و تصمیم‌های بنیادی. کد پیاده‌سازی از فاز ۱ به بعد اضافه می‌شود.

## ۱. مسئله‌ی کسب‌وکار

یک شرکت مالی باید بتواند:

- مشتریان را ثبت و مدیریت کند (KYC ساده‌شده، وضعیت مشتری).
- برای هر مشتری یک یا چند حساب بسازد و موجودی قابل‌استفاده را نگه دارد.
- انتقال وجه **بین حساب‌های داخلی** همان سیستم را انجام دهد (بدون شبکه‌ی پرداخت واقعی).
- تاریخچه‌ی تراکنش‌ها را با وضعیت‌های مشخص نگه دارد و امکان **برگشت (reversal)** با تراکنش جبرانی بدهد.
- هر عملیات حساس را **ممیزی** کند (چه کسی، چه زمانی، چه چیزی).
- دسترسی‌ها را بر اساس نقش و سیاست محدود کند (مشتری فقط حساب‌های خودش).
- پردازش‌های پس‌زمینه (انتشار رویداد، اطلاع‌رسانی) را بدون قربانی‌کردن صحت داده انجام دهد.

## ۲. مرز سیستم (System Context)

```mermaid
flowchart LR
    Customer["مشتری (Customer)"] -->|HTTPS| Web["Blazor Web App\n(FinancialOperations.Web)"]
    Operator["اپراتور / مدیر"] -->|HTTPS| Web
    Web -->|REST/JSON| Api["Web API\n(FinancialOperations.Api)"]
    Api -->|EF Core| Sql[("SQL Server\nمنبع حقیقت تراکنشی")]
    Api -->|Outbox table| Sql
    Worker["Worker Service\n(FinancialOperations.Worker)"] -->|poll Outbox| Sql
    Worker -->|publish| Rabbit["RabbitMQ"]
    Rabbit -->|consume| Worker
    Api -->|OTLP| Otel["OpenTelemetry Collector"]
    Worker -->|OTLP| Otel
    Otel --> Prom["Prometheus"]
    Otel --> Traces["Tracing backend"]
    Grafana["Grafana"] --> Prom
    Mobile["MAUI Blazor Hybrid\n(فاز ۱۲، اختیاری)"] -->|REST/JSON| Api
```

نکات معماری این نمودار:

- **SQL Server تنها منبع حقیقت موجودی و انتقال‌ها است.** هیچ تراکنش مالی بین دو پایگاه‌داده تقسیم نمی‌شود (ADR-002).
- **هیچ سرویس خارجی در مسیر صحت تراکنش نیست.** RabbitMQ فقط برای رویدادهای *پس از commit* استفاده می‌شود؛ اگر بروکر از کار بیفتد، انتقال مالی همچنان درست ثبت می‌شود (Outbox).
- کلاینت‌ها (Web و MAUI) فقط با `Contracts` کار می‌کنند، نه با مدل دامنه.

## ۳. سبک معماری: Modular Monolith + Clean Architecture

```mermaid
flowchart TB
    subgraph Monolith["یک فرآیند استقرار (Modular Monolith)"]
        Api["Api"] --> App["Application"]
        Worker["Worker"] --> App
        App --> Domain["Domain"]
        Infra["Infrastructure"] --> App
        Infra --> Domain
        Api --> Infra
        Worker --> Infra
    end
    Web["Web (Blazor)"] --> Contracts["Contracts"]
    Api --> Contracts
    Mobile["MAUI (فاز ۱۲)"] --> Contracts
```

- **جهت وابستگی همیشه به سمت داخل است:** `Domain` به هیچ چیزی وابسته نیست؛ `Application` فقط به `Domain`؛ `Infrastructure` انتزاع‌های داخل را پیاده می‌کند؛ `Api`/`Worker` فقط ترکیب‌کننده (composition root) هستند.
- **Modular Monolith** انتخاب شده چون در فاز آموزشی، پیچیدگی توزیع‌شده (شبکه، consistency، deployment) ارزش یادگیری تراکنش مالی اتمیک را تحت‌الشعاع قرار می‌دهد. مرزهای ماژول از روز اول شبیه microservice طراحی می‌شوند تا استخراج بعدی ممکن باشد (ADR-001).

## ۴. مؤلفه‌های زمان اجرا

| مؤلفه | نقش | چرا جدا شده |
|---|---|---|
| `FinancialOperations.Api` | نقطه‌ی ورود HTTP، احراز هویت، مجوزدهی، Problem Details | کنترلر نازک؛ منطق کسب‌وکار در Application |
| `FinancialOperations.Worker` | انتشار Outbox، مصرف پیام، retry/DLQ، اطلاع‌رسانی | پردازش پس‌زمینه نباید latency درخواست کاربر را افزایش دهد و باید مستقل از API مقیاس‌پذیر باشد |
| `FinancialOperations.Web` | رابط کاربری Blazor Web App (Radzen) | UI جدا از API؛ همان قرارداد API مصرف می‌شود |
| SQL Server | موجودی، تراکنش، Outbox، AuditLog، Idempotency | تنها مرز تراکنشی مالی |
| RabbitMQ | توزیع رویداد `TransferCompleted` به مصرف‌کننده‌ها | decoupling و at-least-once delivery |

## ۵. جریان اصلی: انتقال وجه (هدف طراحی فاز ۳ و ۴)

```mermaid
sequenceDiagram
    autonumber
    participant C as Client
    participant A as API
    participant H as Transfer Handler (Application)
    participant D as Domain (Account/Transfer)
    participant DB as SQL Server
    participant W as Outbox Publisher (Worker)
    participant Q as RabbitMQ

    C->>A: POST /api/transfers (Idempotency-Key, body)
    A->>A: احراز هویت + مجوزدهی (مالکیت حساب مبدأ)
    A->>H: Send(TransferCommand)
    H->>DB: بررسی IdempotencyRecord (کلید تکراری؟)
    alt کلید تکراری و تکمیل‌شده
        H-->>A: پاسخ اصلی ذخیره‌شده (بدون انتقال مجدد)
    else کلید جدید
        H->>DB: BEGIN TRANSACTION
        H->>D: بارگذاری حساب‌ها + بررسی وضعیت/موجودی
        D->>D: Debit(mبدأ) و Credit(مقصد) به‌صورت یک واحد
        H->>DB: درج Transfer + Transaction + OutboxMessage + IdempotencyRecord
        H->>DB: COMMIT (اتمیک؛ شامل کنترل همزمانی)
        H-->>A: 201 Created + شناسه تراکنش
        Note over W,Q: انتشار فقط پس از commit موفق
        W->>DB: خواندن OutboxMessage منتشرنشده
        W->>Q: publish TransferCompleted
        W->>DB: علامت‌گذاری published_at
    end
```

قواعد غیرقابل‌مذاکره‌ی این جریان (در `docs/architecture/domain-model.md` به‌تفصیل):

1. مبلغ > ۰ و مبدأ ≠ مقصد.
2. هر دو حساب موجود، فعال و در دسترس.
3. موجودی قابل‌استفاده‌ی مبدأ کافی.
4. بدهکار و بستانکار **اتمیک** (یک تراکنش پایگاه‌داده).
5. کلید idempotency تکراری ⇒ تراکنش تکراری ساخته نمی‌شود.
6. تراکنش تکمیل‌شده هرگز بی‌صدا تغییر نمی‌کند؛ اصلاح فقط با تراکنش جبرانی.
7. رویداد **پس از** commit منتشر می‌شود (Outbox)، نه داخل تراکنش.

## ۶. تضمین‌ها و محدودیت‌ها (صادقانه)

| موضوع | تضمین |
|---|---|
| اتمیک بودن انتقال | تضمین‌شده در مرز یک پایگاه‌داده (ACID در SQL Server) |
| همزمانی | با کنترل همزمانی خوش‌بینانه/به‌روزرسانی شرطی روی موجودی + تراکنش؛ جزئیات و دلیل انتخاب در فاز ۳ |
| تحویل پیام | **at-least-once**؛ مصرف‌کننده idempotent است. ما **exactly-once** ادعا نمی‌کنیم |
| سازگاری نهایی | وضعیت‌های مشتق‌شده (اطلاع‌رسانی، گزارش‌ها) نهایتاً سازگارند؛ موجودی حساب همیشه در SQL Server و در لحظه‌ی commit معتبر است |
| شکست بروکر | انتقال مالی موفق می‌ماند؛ پیام بعداً از Outbox منتشر می‌شود |

## ۷. مرزهای ماژول (آماده برای استخراج آینده)

| ماژول | Aggregate/مسئولیت | اگر فردا microservice شود |
|---|---|---|
| Customers | `Customer` (هویت، وضعیت، دسترسی) | سرویس مشتری با API قراردادی |
| Accounts | `Account` (موجودی، وضعیت، مالکیت) | سرویس حساب |
| Transfers | `Transfer` (و `Transaction` به‌عنوان رکورد دفتر) | سرویس انتقال — تنها نویسنده‌ی موجودی |
| Audit | `AuditLog` (append-only) | سرویس ممیزی |
| Messaging | `OutboxMessage`، `IdempotencyRecord`، `Notification` | زیرساخت پیام |

مرزها با **قواعد وابستگی در تست‌های معماری** (فاز ۷) قفل می‌شوند تا به‌تدریج فرسوده نشوند.

## ۸. آنچه آگاهانه انتخاب **نشده** است

- ❌ microservices از روز اول (هزینه‌ی توزیع‌شده بدون سود آموزشی متناسب).
- ❌ PostgreSQL در مسیر انتقال مالی (فقط به‌عنوان افزونه‌ی گزارش‌گیری در آینده).
- ❌ Kafka به‌عنوان پیاده‌سازی دوم اجباری (فقط PoC اختیاری برای مقایسه).
- ❌ Repository جنریک روی همه‌چیز و لایه‌های انتزاعی بی‌مصرف (ADR-004 در فاز ۴).
- ❌ in-memory database به‌جای SQL Server در تست‌هایی که رفتار SQL Server را می‌سنجند.
