# مدل دامنه (Domain Model)

> این سند **طراحی** مدل دامنه است، نه پیاده‌سازی آن (پیاده‌سازی در فاز ۱). قاعده: هر مفهوم فقط وقتی وارد مدل می‌شود که رفتار یا قانونی داشته باشد؛ **برای هر اسم، موجودیت نمی‌سازیم**.

## ۱. نقشه‌ی مفاهیم

| مفهوم | نوع | Aggregate Root؟ | چرا وجود دارد |
|---|---|---|---|
| `Customer` | موجودیت | ✅ | هویت مشتری، وضعیت دسترسی (Active/Suspended/Closed) و مالکیت حساب‌ها. مرز تغییر اطلاعات هویتی. |
| `Account` | موجودیت | ✅ | نگه‌دارنده‌ی موجودی و وضعیت حساب. **تغییر موجودی باید با همزمانی کنترل‌شده و مستقل از Customer انجام شود**؛ بنابراین Aggregate جدا است، نه فرزند Customer. |
| `Transfer` | موجودیت | ✅ | «قصد انتقال» به‌عنوان یک عملیات با چرخه‌ی عمر (Pending → Completed/Failed/Reversed)، کلید idempotency، و مالکیت دو سطر دفتر. مرز تراکنشی مالی. |
| `Transaction` | موجودیت (فرزند Aggregate) | ❌ | **سطر دفتر (ledger entry)** برای یک طرف انتقال: بدهکار یا بستانکار، به همراه موجودی پس از عملیات. تغییرناپذیر پس از ثبت. |
| `Money` | Value Object | — | مقدار پول = مبلغ + ارز، با `decimal` و دقت صریح. از خطای کلاسیک `double` برای پول جلوگیری می‌کند. |
| `AccountNumber` | Value Object | — | قالب و اعتبارسنجی شماره حساب در یک نقطه؛ جایگزین پراکندگی رشته‌ی خام. |
| `Email` | Value Object | — | نرمال‌سازی + اعتبارسنجی ایمیل مشتری (یک بار، نه در هر لایه). |
| `PersonName` | Value Object | — | نام و نام خانوادگی با قاعده‌ی طول/خالی‌نبودن. |
| `Currency` | Value Object (enum-like) | — | محدودکردن ارزهای پشتیبانی‌شده؛ مانع جمع‌کردن مبالغ با ارزهای مختلف. |
| `TransferReference` | Value Object | — | شناسه‌ی خوانا/قابل ارجاع برای پشتیبانی مشتری و صورت‌حساب. |
| `AuditLog` | موجودیت (append-only) | ✅ (ریشه‌ی مستقل) | ثبت تغییرناپذیر اقدامات حساس برای پاسخ به «چه کسی، کِی، چه چیزی». |
| `IdempotencyRecord` | موجودیت (زیرساخت/پیام) | ✅ | جلوگیری از ثبت دوباره‌ی انتقال در اثر retry شبکه/کاربر. |
| `OutboxMessage` | موجودیت (زیرساخت/پیام) | ✅ | انتشار قابل‌اعتماد رویداد پس از commit (بدون تراکنش توزیع‌شده). |
| `Notification` | موجودیت (ماژول پیام) | ✅ | پیام خروجی برای مشتری/اپراتور و وضعیت تحویل آن. |
| `TransactionStatus` / `AccountStatus` / `CustomerStatus` | Enum | — | مجموعه‌ی بسته‌ی وضعیت‌ها؛ جای رشته‌ی جادویی. |

### چرا `Transfer` و `Transaction` دو مفهوم جدا هستند؟

سه دلیل:

1. **معنای کسب‌وکار متفاوت:** `Transfer` یک *عملیات* است (می‌تواند fail شود، برگشت بخورد، idempotent باشد). `Transaction` یک *ثبت حسابداری* است (باید تغییرناپذیر بماند).
2. **دفتر دوطرفه (double-entry):** هر انتقال دو سطر تولید می‌کند (بدهکار مبدأ، بستانکار مقصد) و هر سطر `BalanceAfter` خودش را دارد. این کار «اثبات» درستی موجودی را ممکن می‌کند: `Σ credits − Σ debits = balance`.
3. **ممیزی و گزارش:** تاریخچه‌ی حساب از سطرهای دفتر ساخته می‌شود، در حالی که وضعیت و جزئیات عملیات در `Transfer` می‌ماند.

> نکته‌ی مهم برای مصاحبه: نام `TransactionStatus` در صورت مسئله به **چرخه‌ی عمر `Transfer`** نگاشت می‌شود (`Pending/Completed/Failed/Reversed`). سطر دفتر (`Transaction`) پس از commit عمداً **هیچ وضعیت قابل‌تغییری ندارد**؛ اصلاح فقط با انتقال جبرانی انجام می‌شود.

## ۲. نمودار مدل

```mermaid
classDiagram
    class Customer {
        +Guid Id
        +PersonName Name
        +Email Email
        +CustomerStatus Status
        +DateTimeOffset RegisteredAt
        +Register(...) Result~Customer~
        +Suspend(reason) Result
        -List~Account~ _accounts
    }
    class Account {
        +Guid Id
        +Guid CustomerId
        +AccountNumber Number
        +Currency Currency
        +Money Balance
        +Money AvailableBalance
        +AccountStatus Status
        +byte[] RowVersion
        +Debit(Money) Result
        +Credit(Money) Result
        +Freeze(reason) Result
    }
    class Transfer {
        +Guid Id
        +Guid SourceAccountId
        +Guid DestinationAccountId
        +Money Amount
        +TransferStatus Status
        +TransferReference Reference
        +string IdempotencyKey
        +Guid? ReversalOfTransferId
        +DateTimeOffset RequestedAt
        +DateTimeOffset? CompletedAt
        +List~Transaction~ LedgerEntries
        +Complete()
        +Fail(reason)
        +MarkReversed(compensatingTransferId)
    }
    class Transaction {
        +Guid Id
        +Guid AccountId
        +Guid TransferId
        +LedgerDirection Direction
        +Money Amount
        +Money BalanceAfter
        +DateTimeOffset OccurredAt
    }
    class AuditLog {
        +Guid Id
        +Guid? ActorUserId
        +string Action
        +string TargetType
        +Guid? TargetId
        +string PayloadJson
        +DateTimeOffset OccurredAt
    }
    class IdempotencyRecord {
        +Guid Id
        +string Key
        +Guid? UserId
        +string RequestHash
        +int ResponseStatusCode
        +string ResponseBody
        +DateTimeOffset CreatedAt
    }
    class OutboxMessage {
        +Guid Id
        +string Type
        +string Payload
        +DateTimeOffset OccurredAt
        +DateTimeOffset? ProcessedAt
        +int Attempts
        +string? Error
    }
    class Notification {
        +Guid Id
        +Guid CustomerId
        +string Title
        +string Body
        +NotificationStatus Status
        +DateTimeOffset CreatedAt
    }

    Customer "1" --> "0..*" Account : owns
    Account "1" --> "0..*" Transaction : ledger
    Transfer "1" --> "2" Transaction : produces
    Transfer "0..1" --> "1" Transfer : reversalOf
    Customer "1" --> "0..*" Notification : receives
```

> `Transaction.AccountId` / `TransferId` در پایگاه‌داده رابطه‌ی واقعی دارند؛ در مدل، سطرهای دفتر **داخل** مرز `Transfer` ایجاد می‌شوند (به همین دلیل فرزند Aggregate هستند).

## ۳. Aggregateها و مرزهای آن‌ها

| Aggregate Root | اعضای داخل مرز | چه چیزی از بیرون فقط با Id قابل ارجاع است |
|---|---|---|
| `Customer` | `PersonName`, `Email` (VOها) | `Account`ها فقط با `CustomerId` |
| `Account` | `Money`, `AccountNumber`, `RowVersion` | `Customer` (فقط Id)، `Transfer` (فقط Id) |
| `Transfer` | `Transaction` (سطرهای دفتر)، `Money`, `TransferReference` | `Account` (فقط Id) |

**قاعده:** یک تراکنش پایگاه‌داده، حداکثر یک Aggregate از هر نوع را می‌نویسد؛ اما انتقال وجه به‌ناچار دو `Account` را در **همان** تراکنش تغییر می‌دهد. به همین دلیل، به‌جای پنهان‌کردن این واقعیت، آن را در یک **Use Case صریح** (`TransferMoneyCommandHandler`) با یک `IUnitOfWork` و کنترل همزمانی صریح مدل می‌کنیم — به‌جای تلاش برای ساختن یک Aggregate غول که هر سه را در خود دارد.

## ۴. Value Objectها (و چرایی)

| VO | قواعد | چرا VO و نه `string`/`decimal` خام |
|---|---|---|
| `Money` | مبلغ ≥ ۰ در ساخت؛ `decimal(19,4)`؛ ارز اجباری؛ جمع/تفریق فقط با ارز یکسان | جلوگیری از خطای گردکردن `double`، جلوگیری از جمع ریال با دلار، یک نقطه‌ی اعتبارسنجی |
| `AccountNumber` | الگوی ثابت (مثلاً `IR` + ۲۲ رقم شبیه‌سازی‌شده)، یکتا در سیستم | جلوگیری از عبور شماره‌ی نامعتبر به لایه‌های بعد |
| `Email` | نرمال‌سازی (lowercase، trim) + اعتبارسنجی فرمت | یکسان‌سازی داده و مقایسه‌ی یکتا |
| `PersonName` | غیرخالی، حداکثر طول | جلوگیری از نام خالی در چند نقطه |
| `TransferReference` | یکتا، خوانا (مثل `TRF-2026-000123`) | پشتیبانی مشتری بدون افشای Id داخلی |
| `Currency` | مجموعه‌ی بسته (مثلاً `IRR`, `USD`) | محدودکردن دامنه‌ی معتبر |

قاعده‌ی ارزش: VO **تغییرناپذیر (immutable)** است و در سازنده/`Create` نتیجه‌ی `Result` برمی‌گرداند؛ برای تغییر، نمونه‌ی جدید ساخته می‌شود.

## ۵. Invariantهای کسب‌وکار و محل اجرای آن‌ها

| # | Invariant | لایه‌ی اجرا | نحوه‌ی اجرا |
|---|---|---|---|
| ۱ | مبلغ انتقال > ۰ | Domain | `Money.Create` + `Transfer.Create` |
| ۲ | مبدأ ≠ مقصد | Domain | `Transfer.Create` |
| ۳ | هر دو حساب موجود و `Active` | Domain + Application | `Account.Debit/Credit` وضعیت را می‌سنجند؛ وجود حساب در Handler |
| ۴ | موجودی قابل‌استفاده‌ی مبدأ کافی | Domain | `Account.Debit` (منبع واحد حقیقت) |
| ۵ | بدهکار/بستانکار اتمیک | Infrastructure | یک `IDbContextTransaction` برای همه‌ی تغییرات |
| ۶ | idempotency (بدون انتقال تکراری) | Application + Infrastructure | `IdempotencyRecord` با ایندکس یکتا روی `(Key, UserId)` |
| ۷ | تراکنش تکمیل‌شده تغییر نمی‌کند | Domain + Infrastructure | سطرهای دفتر immutable؛ دامنه هیچ setter برای تغییر مبلغ/طرفین ندارد |
| ۸ | برگشت = تراکنش جبرانی | Application + Domain | `Transfer.ReversalOfTransferId` + انتقال جدید با جهت معکوس |
| ۹ | اقدام مدیریتی حساس ممیزی می‌شود | Application + Infrastructure | نوشتن `AuditLog` در همان تراکنش |
| ۱۰ | مشتری فقط حساب‌های خودش | Api + Application | Policy/Resource-based authorization + بررسی `CustomerId` در Handler (نه فقط در UI) |
| ۱۱ | ارز مبدأ و مقصد یکسان (در دامنه‌ی فعلی) | Domain | `Transfer.Create` — تبدیل ارز خارج از دامنه‌ی این فاز |
| ۱۲ | `AvailableBalance ≤ Balance` | Domain | `Account` |

**اصل:** Invariantهایی که فقط به یک Aggregate مربوط‌اند، **داخل** دامنه اجرا می‌شوند (غیرقابل دور زدن). قواعدی که به چند Aggregate یا به هویت کاربر نیاز دارند، در Application اجرا می‌شوند و با تست‌های همزمانی محافظت می‌شوند.

## ۶. Domain Eventها

| رویداد | زمان | مصرف‌کننده |
|---|---|---|
| `CustomerRegisteredDomainEvent` | ثبت موفق مشتری | اطلاع‌رسانی خوش‌آمد |
| `AccountCreatedDomainEvent` | ساخت حساب | ممیزی |
| `AccountStatusChangedDomainEvent` | Freeze/Close/Activate | ممیزی، اطلاع‌رسانی |
| `TransferCompletedDomainEvent` | پس از commit موفق انتقال | اطلاع‌رسانی، گزارش، (اختیاری) Kafka PoC |
| `TransferFailedDomainEvent` | شکست انتقال | ممیزی/هشدار |
| `TransferReversedDomainEvent` | ثبت انتقال جبرانی | اطلاع‌رسانی |

قواعد: رویداد از دامنه «برافراشته» می‌شود، در Application به `OutboxMessage` تبدیل می‌شود، و **فقط پس از commit** توسط Worker منتشر می‌شود. رویداد داخل تراکنش منتشر نمی‌شود (نقص رایج و خطرناک).

## ۷. مرزهای تراکنش (Transaction Boundaries)

```mermaid
flowchart LR
    subgraph T1["تراکنش ۱ — انتقال وجه (اتمیک)"]
        A1["Account(مبدأ).Debit"] --> A2["Account(مقصد).Credit"]
        A2 --> A3["Transfer + 2 Transaction"]
        A3 --> A4["OutboxMessage"]
        A4 --> A5["IdempotencyRecord"]
    end
    T1 -->|commit| P["انتشار پیام (خارج از تراکنش)"]
```

- محدوده‌ی تراکنش: `BEGIN … COMMIT` در `ApplicationDbContext`، شامل دو حساب، `Transfer`، سطرهای دفتر، `OutboxMessage` و `IdempotencyRecord`.
- عملیات **غیرمالی** (ارسال ایمیل/پیام، فراخوانی سرویس خارجی) هرگز داخل تراکنش مالی نیست.
- در صورت شکست هر مرحله: `ROLLBACK` و ثبت `Transfer` با وضعیت `Failed` در تراکنش جداگانه (یا صرفاً عدم ثبت، بسته به تصمیم فاز ۳ — در ADR مستند می‌شود).

## ۸. مدیریت همزمانی (خلاصه‌ی طراحی؛ جزئیات فاز ۳)

سناریوی خطر: دو درخواست هم‌زمان از یک حساب، هر دو موجودی کافی می‌بینند.

راهکارهای ممکن:

| راهکار | مزیت | عیب |
|---|---|---|
| Optimistic concurrency با `rowversion` روی `Account` | بدون قفل طولانی؛ مناسب نرخ تداخل پایین | نیاز به retry منطقی در Handler |
| `UPDATE … WHERE Balance >= @amount` (به‌روزرسانی شرطی) | اتمیک و مقاوم زیر بار | نیاز به SQL دقیق/`ExecuteUpdate` و بازخوانی |
| Pessimistic (`UPDLOCK/ROWLOCK`) | ساده در ذهن | قفل، ریسک deadlock، کاهش throughput |
| Serializable | قوی‌ترین | بیشترین contention و retry |

تصمیم اولیه‌ی پروژه: **optimistic concurrency با `RowVersion` روی `Account` + ترتیب ثابت قفل‌گیری/به‌روزرسانی (بر اساس `Id`)** تا deadlock بین دو انتقال معکوس کاهش یابد؛ در صورت تداخل، کل تراکنش rollback و با محدودیت مشخص retry می‌شود. دلیل انتخاب و اندازه‌گیری در ADR فاز ۳ و تست همزمانی فاز ۷ مستند خواهد شد.

## ۹. چیزهایی که عمداً مدل **نشده‌اند**

| مورد | دلیل |
|---|---|
| `Bank`، `Branch`، `Card` | در دامنه‌ی شبیه‌سازی داخلی رفتاری ندارند؛ فقط نویز مدل‌اند |
| `Address` به‌عنوان Aggregate | فقط داده‌ی توصیفی است؛ VO کافی است (و فعلاً خارج از دامنه) |
| `Fee`/`Commission` | قاعده‌ی مالی اضافی؛ اگر اضافه شود، VO/Policy جدا می‌شود نه پراپرتی پراکنده |
| `Hold`/`Reservation` روی موجودی | `AvailableBalance` امروز برابر `Balance` است؛ Hold در فاز بعد با Invariant مستند اضافه می‌شود |
| `ExchangeRate` | تبدیل ارز خارج از محدوده‌ی فعلی است؛ Invariant «ارز یکسان» فعال است |

## ۱۰. پرسش‌های مصاحبه‌ای مرتبط با این مدل

1. چرا `Account` را فرزند `Customer` نکردید؟ (پاسخ: مرز تراکنشی و همزمانی؛ بارگذاری کل مشتری برای تغییر موجودی گران و پرتنش است.)
2. چرا `Money` VO است ولی `decimal` خام کافی نیست؟
3. تفاوت Entity و Value Object در این مدل کجاست؟
4. چرا سطر دفتر را تغییرناپذیر کردید و برگشت را با تراکنش جبرانی انجام می‌دهید؟
5. اگر فردا لازم شد انتقال بین دو ارز انجام شود، چه چیزی تغییر می‌کند؟ (VO نرخ ارز + Policy تبدیل + Invariant جدید؛ ساختار Aggregate دست‌نخورده می‌ماند.)
