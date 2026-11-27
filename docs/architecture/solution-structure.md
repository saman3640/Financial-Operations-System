# ساختار راه‌حل و قوانین وابستگی

## ۱. درخت پوشه‌ها (ساختار پایه؛ پوشه‌های داخلی در فازهای ۱ و ۲ اضافه شده‌اند)

```
FinancialOperations/
├── src/
│   ├── FinancialOperations.Domain/
│   ├── FinancialOperations.Application/
│   ├── FinancialOperations.Infrastructure/
│   ├── FinancialOperations.Api/
│   ├── FinancialOperations.Worker/
│   ├── FinancialOperations.Web/
│   └── FinancialOperations.Contracts/
├── tests/
│   ├── FinancialOperations.UnitTests/
│   ├── FinancialOperations.IntegrationTests/
│   └── FinancialOperations.ArchitectureTests/
├── deploy/
│   ├── docker/
│   ├── monitoring/
│   └── scripts/
├── docs/
│   ├── architecture/
│   │   └── diagrams/
│   ├── learning/
│   ├── decisions/
│   ├── api/
│   └── interview/
├── Directory.Build.props
├── .editorconfig
├── global.json
├── FinancialOperations.sln
├── README.md
└── LEARNING_PROGRESS.md
```

## ۲. مسئولیت هر پروژه

| پروژه | نوع | مسئولیت | چه چیزی **نباید** داخلش باشد |
|---|---|---|---|
| `Domain` | classlib | موجودیت‌ها، Aggregate Rootها، Value Objectها، Domain Eventها، Invariantها، خطاهای دامنه، اینترفیس‌های دامنه | EF Core، ASP.NET Core، DTO، ILogger، RabbitMQ، SQL |
| `Application` | classlib | Command/Query، Handler، Validator، اینترفیس‌های موردنیاز (پورت)، هماهنگی Use Case | DbContext مستقیم، جزئیات HTTP، کد SQL، تنظیمات زیرساخت |
| `Infrastructure` | classlib | `DbContext`، Configurationهای EF، مهاجرت‌ها، Repositoryهای واقعی، پیاده‌سازی بروکر پیام، ساعت سیستم، سرویس‌های خارجی | منطق کسب‌وکار، قواعد دامنه |
| `Api` | webapi | Composition root، endpointها، middleware، احراز هویت/مجوزدهی، Problem Details، OpenAPI | منطق کسب‌وکار، کوئری EF مستقیم در کنترلر |
| `Worker` | worker | Outbox publisher، مصرف‌کننده‌ها، retry/DLQ، jobهای زمان‌بندی‌شده | قواعد دامنه‌ی تکراری (از Application استفاده می‌کند) |
| `Web` | blazor | رابط کاربری، کامپوننت‌های مشترک، design system، تم روشن/تیره | دسترسی به Domain/Application، تکرار قواعد کسب‌وکار |
| `Contracts` | classlib | DTOهای قراردادی API (Request/Response)، ثابت‌ها، DataAnnotations اعتبارسنجی شکل | هیچ وابستگی به دامنه، EF، یا ASP.NET Core (حداکثر `System.ComponentModel.DataAnnotations` و `System.Text.Json` attributes) |

## ۳. گراف وابستگی‌ها (واقعیت پروژه، قابل بررسی در `.csproj`ها)

```mermaid
flowchart LR
    Domain["Domain"]
    Application["Application"] --> Domain
    Infrastructure["Infrastructure"] --> Application
    Infrastructure --> Domain
    Api["Api"] --> Application
    Api --> Infrastructure
    Api --> Contracts
    Worker["Worker"] --> Application
    Worker --> Infrastructure
    Web["Web"] --> Contracts
    ContractProj["Contracts"]

    UnitTests["UnitTests"] --> Domain
    UnitTests --> Application
    IntegrationTests["IntegrationTests"] --> Api
    IntegrationTests --> Infrastructure
    ArchitectureTests["ArchitectureTests"] --> Domain
    ArchitectureTests --> Application
    ArchitectureTests --> Infrastructure
    ArchitectureTests --> Api
    ArchitectureTests --> Contracts
```

قاعده‌ی طلایی: **هیچ فلش برگشتی وجود ندارد.** `Domain` به هیچ پروژه‌ای وابسته نیست؛ `Web` فقط `Contracts` را می‌شناسد تا UI مجبور شود از API عبور کند (و نشود منطق دامنه را در کلاینت تکرار کرد).

## ۴. چرا `Contracts` جدا شده است؟

سه دلیل عملی:

1. **قرارداد پایدار:** تغییر ساختار داخلی دامنه نباید کلاینت را بشکند. DTO مرز نسخه‌پذیری است.
2. **جلوگیری از نشت موجودیت EF:** اگر API موجودیت دامنه را برگرداند، تغییر مدل = تغییر API. `Contracts` این کوپلینگ را قطع می‌کند.
3. **مصرف مشترک:** Blazor Web و MAUI (فاز ۱۲) همان DTOها را استفاده می‌کنند؛ منبع واحد حقیقت برای شکل داده.

`Contracts` آگاهانه **بدون** وابستگی به `Domain` است؛ در غیر این صورت تبدیل‌ها دوطرفه و دامنه به مرز API نشت می‌کند.

## ۵. قواعد نام‌گذاری

| مورد | قاعده | مثال |
|---|---|---|
| Solution | PascalCase | `FinancialOperations` |
| پروژه‌ها و namespace | `FinancialOperations.<Layer>` | `FinancialOperations.Domain.Accounts` |
| Command / Query | `{Action}{Aggregate}Command/Query` | `TransferMoneyCommand`، `GetAccountByIdQuery` |
| Handler | `{Command/Query}Handler` | `TransferMoneyCommandHandler` |
| Validator | `{Command}Validator` | `TransferMoneyCommandValidator` |
| خطاهای دامنه | `{Aggregate}Errors` | `AccountErrors` |
| Domain Event | `{Aggregate}{PastTense}DomainEvent` | `TransferCompletedDomainEvent` |
| DTO | `{Entity}Response` / `{Action}{Entity}Request` | `AccountResponse`، `CreateCustomerRequest` |
| شناسه‌ها | صرفاً انگلیسی؛ متن‌های نمایشی/مستندات فارسی | — |

طبق خواسته‌ی پروژه: **کد، نام کلاس‌ها، متدها و namespaceها انگلیسی؛ مستندات آموزشی فارسی.**

## ۶. انحراف‌ها از ساختار پیشنهادی و دلیل آن‌ها

| مورد | تغییر | دلیل |
|---|---|---|
| `global.json` و `Directory.Build.props` اضافه شد | pin کردن SDK 10.0.301 و تنظیمات مشترک (nullable، LangVersion، تحلیل کد) | جلوگیری از drift نسخه بین ماشین‌ها و تکرار نکردن تنظیمات در ۱۰ پروژه |
| `.editorconfig` اضافه شد | یکسان‌سازی سبک کد | کیفیت کد در پروژه‌ی Enterprise و مصاحبه قابل دفاع باشد |
| پوشه‌ی `docs/architecture/diagrams/` خالی ساخته شد | نمودارها فعلاً داخل `.md` با Mermaid | Mermaid در Git قابل review است؛ فایل تصویری جداگانه در این فاز ارزش افزوده ندارد (در صورت نیاز فازهای بعد اضافه می‌شود) |
| `FinancialOperations.sln` کلاسیک | SDK 10 به‌صورت پیش‌فرض `.slnx` می‌سازد؛ ما `--format sln` را انتخاب کردیم | سازگاری با GitLab CI، ابزارهای قدیمی‌تر و سرورهای build سازمانی؛ در صورت تصمیم به `.slnx` یک ADR ثبت می‌شود |
| پین `Microsoft.OpenApi 2.13.1` | یک `PackageReference` مستقیم در پروژه‌ی `Api` | رفع هشدار high-severity `NU1903` که از پکیج transitive می‌آمد (ADR-004) |
| MAUI از فاز ۱۲ | همان‌طور که خواسته شده بود | تمرکز روی پایداری API و Web پیش از کلاینت دوم |
| `Contracts` از `Domain` جدا نگه داشته شد | پیشنهاد اولیه فقط نام پروژه را داشت | دلیل در بخش ۴ |
| DataAnnotations در `Contracts` | attributeها روی پارامتر primary constructor با `[property: ...]` | اعتبارسنجی شکل درست در مرز API بماند و DTO خودتوصیف باشد؛ ASP.NET Core مقدار را از property می‌خواند |
| مخزن‌های درون‌حافظه‌ای در `Infrastructure/Persistence/InMemory` | placeholder فاز ۲ | امکان اجرای واقعی API پیش از EF Core؛ در فاز ۳ با همان اینترفیس‌های `Application` جایگزین می‌شوند |

## ۷. نقطه‌ی ترکیب (Composition Root)

`Api/Program.cs` و `Worker/Program.cs` تنها جایی هستند که DI همه‌ی لایه‌ها به هم وصل می‌شود:

```csharp
builder.Services
    .AddApplication()      // فاز ۲: Use Caseها (Scoped)؛ فاز ۵: MediatR + Validators + Behaviors
    .AddInfrastructure();  // فاز ۲: مخزن‌های درون‌حافظه‌ای؛ فاز ۳: DbContext, Repositories, Broker
```

این کار باعث می‌شود `Application` و `Domain` قابل تست بدون میزبان باشند و «new کردن» وابستگی‌ها در کد کسب‌وکار ممنوع بماند (ضدالگوی Service Locator).
