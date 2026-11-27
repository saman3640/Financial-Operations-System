# ۰۳ — C# پیشرفته‌ی کاربردی: record، nullable، Result و async/await

> سند آموزشی فاز ۱. هدف: یاد بگیرید کدام قابلیت زبان **برای چه مشکلی** استفاده می‌شود؛ نه فهرست‌کردن ویژگی‌ها. همه‌ی مثال‌ها از کد واقعی `FinancialOperations.Domain` گرفته شده‌اند.

---

## ۱. این مفهوم چیست؟

مجموعه‌ای از قابلیت‌های C#/‏.NET که در کد دامنه‌ی این پروژه استفاده شده‌اند:

| قابلیت | کاربرد در این پروژه |
|---|---|
| `record` | Value Objectهای تغییرناپذیر: `Money`, `Email`, `PersonName`, `AccountNumber`, `TransferReference` |
| `sealed class` + سازنده‌ی خصوصی | Aggregate Rootها (`Account`, `Customer`, `Transfer`) که فقط با Factory ساخته می‌شوند |
| Nullable Reference Types | جلوگیری از `null` ناخواسته در ورودی‌های عمومی (`string? firstName`) |
| `Result` / `Result<T>` | بیان خطای کسب‌وکار به‌صورت **داده**، نه استثنا |
| `readonly` / `IReadOnlyList` | جلوگیری از تغییر مجموعه‌ی سطرهای دفتر از بیرون Aggregate |
| `async`/`await` + `CancellationToken` | قرارداد لایه‌های Application/Infrastructure (فاز ۲ و ۳) |
| `DateTimeOffset` | زمان با offset صریح، به‌جای `DateTime` مبهم |
| Collection expression `[]` | `private readonly List<Transaction> _ledgerEntries = [];` |

## ۲. چرا به آن نیاز داریم؟

هر یک از این‌ها یک کلاس خطا را حذف می‌کند:

- `record` + سازنده‌ی خصوصی ⇒ هیچ‌کس نمی‌تواند `new Money(-5, ...)` بنویسد؛ تنها راه ساخت، `Money.Create` است.
- Nullable Reference Types ⇒ امضای `PersonName.Create(string? firstName, string? lastName)` به کامپایلر و خواننده می‌گوید «ورودی ممکن است null باشد و ما آن را مدیریت می‌کنیم».
- `Result` ⇒ «موجودی کافی نیست» یک **نتیجه‌ی معتبر** است؛ با استثنا، مسیر عادی کسب‌وکار به `try/catch` تبدیل می‌شود و هزینه‌ی performance هم دارد.
- `CancellationToken` ⇒ درخواست لغوشده‌ی کاربر، کوئری دیتابیس و کار پس‌زمینه را متوقف می‌کند (فاز ۲ و ۳).
- `DateTimeOffset` ⇒ در سیستم مالی، «۲۳:۵۰ به وقت تهران» و «۲۰:۲۰ UTC» یک لحظه‌اند؛ `DateTime` بدون offset این را گم می‌کند.

## ۳. چه مشکلی را حل می‌کند؟

| مشکل واقعی | قابلیت | نتیجه |
|---|---|---|
| دور زدن اعتبارسنجی با `new` | سازنده‌ی خصوصی + Factory | تنها مسیر ساخت، اعتبارسنجی‌شده است |
| مقایسه‌ی مرجع به‌جای مقدار (`==` روی کلاس) | `record` | برابری مقداری رایگان |
| `NullReferenceException` در لایه‌ی عمیق | NRT + `is null` صریح | خطا در مرز ورودی، نه در عمق |
| `throw` برای قاعده‌ی کسب‌وکار | `Result` | کنترل جریان شفاف و قابل تست |
| تغییر مجموعه از بیرون | `IReadOnlyList` + فیلد خصوصی | Aggregate تنها مالک سطرهای دفتر |
| گردکردن پول با `double` | `decimal` + دقت صریح | نتیجه‌ی قابل حسابرسی |

## ۴. چگونه در داخل کار می‌کند؟

### ۴.۱. `record` برای Value Object

```csharp
public sealed record Money
{
    private Money(decimal amount, Currency currency) { Amount = amount; Currency = currency; }

    public decimal Amount { get; }
    public Currency Currency { get; }

    public static Result<Money> Create(decimal amount, Currency currency) { /* اعتبارسنجی */ }
}
```

- `record` برابری مقداری می‌دهد: `Money.Create(100, Irr).Value == Money.Create(100, Irr).Value` → `true`.
- `sealed` جلوی ارث‌بری و شکستن Invariant را می‌گیرد.
- سازنده خصوصی + `Create` = «الگوی سازنده‌ی محافظت‌شده».

نکته‌ی ظریف: `record` به‌طور پیش‌فرض `with` می‌دهد که برای `sealed record` با سازنده‌ی خصوصی هنوز کار می‌کند؛ اگر روزی فیلدی اضافه شد که باید دوباره اعتبارسنجی شود، `with` می‌تواند میان‌بر باشد. راه‌حل: ثبت `With` سفارشی یا استفاده از `record struct`/کلاس معمولی. در این پروژه `with` استفاده نمی‌شود و اعتبارسنجی در `Create` متمرکز است.

### ۴.۲. `sealed class` برای Aggregate

```csharp
public sealed class Account
{
    private Account(...) { ... }              // ORM در فاز ۳ از سازنده‌ی خالی استفاده می‌کند
    private Account() { Number = null!; ... } // فقط برای EF Core
    public static Result<Account> Open(...)   // تنها راه ساخت معتبر
}
```

`null!` تنها جایی مجاز است که ORM مقدار را بعداً پر می‌کند؛ دلیلش با کامنت مستند شده است.

### ۴.۳. Nullable Reference Types در عمل

```csharp
public static Result<PersonName> Create(string? firstName, string? lastName)
{
    var normalized = firstName?.Trim();
    if (string.IsNullOrEmpty(normalized)) return PersonNameErrors.FirstNameRequired;
    ...
}
```

- `string?` می‌گوید null **مجاز** است؛ اگر آن را نادیده بگیرید، کامپایلر هشدار می‌دهد.
- `string.IsNullOrEmpty` بعد از `?.Trim()` هم `null` و هم رشته‌ی خالی/فضا را می‌گیرد.
- در توابع عمومی، `ArgumentNullException.ThrowIfNull(amount)` برای آرگومان‌هایی است که **نباید** null باشند (خطای برنامه‌نویس، نه ورودی کاربر).

### ۴.۴. `Result` به‌جای استثنا؛ و کجا استثنا می‌ماند؟

```csharp
var result = account.Debit(Money.Create(150, Currency.Irr).Value);
if (result.IsFailure) return result.Error;   // مثلاً Account.InsufficientFunds
```

قاعده‌ی پروژه:

| وضعیت | ابزار |
|---|---|
| قاعده‌ی کسب‌وکار نقض شده (موجودی کم، حساب غیرفعال، ارز متفاوت) | `Result` |
| ورودی کاربر نامعتبر است | `Result` (فاز ۲ آن را به 400/422 تبدیل می‌کند) |
| برنامه‌نویس اشتباه کرده (`result.Value` روی نتیجه‌ی شکست) | `InvalidOperationException` |
| خطای زیرساخت (قطعی دیتابیس، تایم‌اوت) | استثنا (فاز ۳) |

```csharp
public T Value => IsSuccess
    ? _value!
    : throw new InvalidOperationException($"Cannot access the value of a failed result ({Error}).");
```

این استثنا هرگز در مسیر عادی رخ نمی‌دهد؛ نقشش «کمربند ایمنی» است.

### ۴.۵. `async`/`await` و `CancellationToken`

در فاز ۱ دامنه کاملاً **همگام (synchronous)** است: محاسبه‌ی موجودی I/O ندارد و `async` کردن آن، هزینه‌ی ماشین‌وضعیت بدون فایده است. قاعده:

- دامنه: همگام.
- Application/Infrastructure: `Task<T>` + `CancellationToken` در همه‌ی امضاها.
- هرگز `async void` (به‌جز event handler)، هرگز `.Result`/`.Wait()` (deadlock و مصرف thread).

```csharp
// فاز ۲/۳
Task<Result<Guid>> HandleAsync(TransferMoneyCommand command, CancellationToken cancellationToken);
await db.Accounts.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
```

### ۴.۶. زمان: `DateTimeOffset` و پارامتر صریح

`CompletedAt`، `RegisteredAt` و `RequestedAt` از بیرون پاس داده می‌شوند (نه `DateTimeOffset.UtcNow` داخل دامنه). دو فایده:

1. تست قطعی و بدون `Thread.Sleep`.
2. امکان تزریق `TimeProvider` در لایه‌های بالاتر برای سناریوهای زمانی.

## ۵. چه جایگزین‌هایی وجود دارد؟

| نیاز | گزینه‌ها | چرا این را انتخاب کردیم |
|---|---|---|
| Value Object | `record class` / `record struct` / کلاس دستی با `Equals` | `record` کم‌کدترین و درست‌ترین برابری مقداری؛ `struct` برای پرهیز از allocation، ولی سربار کپی و مقدار پیش‌فرض ناامن |
| خطای کسب‌وکار | استثنا / `bool` + out / `Result` / `OneOf` | `Result` صریح، تست‌پذیر و بدون وابستگی |
| ساخت معتبر | سازنده‌ی عمومی + اعتبارسنجی / Factory / Builder | Factory تنها راه ساخت معتبر است |
| زمان | `DateTime` / `DateTimeOffset` / `DateOnly`+`TimeOnly` | `DateTimeOffset` برای لحظه‌ی مطلق |
| عدم‌قطعیت | `DateTime.UtcNow` مستقیم / `TimeProvider` | زمان به‌عنوان پارامتر، سپس `TimeProvider` |

## ۶. مزایا و معایب

**مزایا:** کد خودمستند؛ خطاها در زمان کامپایل؛ دامنه‌ی بدون وابستگی؛ تست سریع و قطعی؛ کد قابل بازبینی در مصاحبه.

**معایب:** `Result` نیاز به `if` دارد و زنجیره‌ی عملیات را طولانی می‌کند (راه‌حل: متدهای `Map`/`Bind` در صورت نیاز، نه از روز اول)؛ سازنده‌ی خصوصی + ORM نیاز به سازنده‌ی خالی و `null!` دارد؛ NRT در مرزهای extern (JSON، دیتابیس) باید با احتیاط مدیریت شود.

## ۷. در این پروژه چگونه پیاده شده است؟

- `src/FinancialOperations.Domain/Common/Result.cs` — `Result`, `Result<T>` با تبدیل ضمنی از `Error`.
- `src/FinancialOperations.Domain/Common/Error.cs` — خطا به‌شکل `record` با `Code` پایدار و `Type`.
- Value Objectها با `sealed record` + سازنده‌ی خصوصی + `Create` برگرداننده‌ی `Result<T>`.
- Aggregateها با `sealed class` + سازنده‌ی خصوصی + `Open`/`Register`/`Create`.
- `IReadOnlyList<Transaction> LedgerEntries => _ledgerEntries;` — مالکیت مجموعه فقط داخل `Transfer`.
- تست‌ها با `Assert.True(result.IsFailure)` و بررسی **کد خطا** (نه متن پیام) نوشته شده‌اند.

## ۸. کدام فایل‌ها و کلاس‌ها آن را نشان می‌دهند؟

| فایل | نقش |
|---|---|
| `src/FinancialOperations.Domain/Common/Result.cs` | پیاده‌سازی `Result` / `Result<T>` |
| `src/FinancialOperations.Domain/Common/Error.cs` | خطای دامنه به‌صورت داده |
| `src/FinancialOperations.Domain/Common/Currency.cs` | enum بسته‌ی ارز |
| `src/FinancialOperations.Domain/Customers/PersonName.cs` | نمونه‌ی NRT + `record` |
| `src/FinancialOperations.Domain/Accounts/Account.cs` | Aggregate با رفتار و بدون setter عمومی |
| `src/FinancialOperations.Domain/Transfers/Transfer.cs` | مالکیت مجموعه با `IReadOnlyList` |
| `tests/FinancialOperations.UnitTests/Domain/*.cs` | تست رفتار و کد خطا |

## ۹. اشتباهات رایج

1. **`record` با سازنده‌ی عمومی برای VO:** `new Money(-1, ...)` ممکن می‌شود؛ اعتبارسنجی دور زده می‌شود.
2. **استثنا برای قاعده‌ی کسب‌وکار:** موجودی ناکافی استثنا نیست؛ نباید لاگ error تولید کند.
3. **`async void` یا `.Result`:** deadlock در ASP.NET Core و از دست رفتن `CancellationToken`.
4. **`async` کردن دامنه:** سربار بدون I/O.
5. **`DateTime.Now` در دامنه:** تست غیرقطعی و باگ منطقه‌ی زمانی.
6. **`null!` بی‌دلیل:** سرکوب هشدار بدون مستندسازی، NRT را بی‌اثر می‌کند.
7. **مقایسه‌ی `Money` با `==` روی کلاس غیر record:** برابری مرجع، همیشه `false`.
8. **`IEnumerable` قابل تغییر در خروجی Aggregate:** فراخوان می‌تواند `Add` کند و Invariant را بشکند.
9. **گرفتن `CancellationToken` و پاس ندادن آن به پایین:** لغو درخواست بی‌اثر می‌شود.

## ۱۰. سؤالات مصاحبه

1. تفاوت `record class` و `record struct` و کِی هر کدام؟
2. چرا Value Object را با سازنده‌ی خصوصی می‌سازید؟ مزیت نسبت به اعتبارسنجی در سرویس چیست؟
3. `Result` در برابر استثنا: معیار انتخاب شما چیست؟
4. Nullable Reference Types در زمان اجرا چه می‌کند؟ (پاسخ: فقط متادیتای کامپایل و تحلیل ایستا؛ `null` را در runtime مسدود نمی‌کند.)
5. چرا `async` در دامنه لازم نیست؟
6. `DateTime` و `DateTimeOffset` چه تفاوتی دارند و کدام را برای رویداد مالی انتخاب می‌کنید؟
7. `CancellationToken` را تا کجا منتقل می‌کنید و اگر فراموش شود چه اتفاقی می‌افتد؟
8. چطور از تغییر مجموعه‌ی داخلی Aggregate جلوگیری می‌کنید؟

## ۱۱. پاسخ‌های نمونه و تمرین‌ها

**پاسخ نمونه (سؤال ۳):** «قاعده‌ی کسب‌وکار بخشی از جریان عادی برنامه است: کاربر ممکن است موجودی کافی نداشته باشد و این خطای برنامه نیست. با `Result` مسیر موفق و ناموفق در امضای متد دیده می‌شود، تست ساده است، و لاگ‌ها با خطای واقعی (قطعی دیتابیس) مخلوط نمی‌شوند. برای خطای برنامه‌نویس و خطای زیرساخت، استثنا باقی می‌ماند.»

**پاسخ نمونه (سؤال ۴):** «NRT یک ویژگی تحلیل ایستاست؛ در runtime فقط attribute تولید می‌شود. پس مرزهای ورودی (JSON، دیتابیس، پارامترهای عمومی) باید null را واقعاً بررسی کنند. به همین دلیل `Create`ها با `string?` شروع می‌کنند و `IsNullOrEmpty` را چک می‌کنند.»

**تمرین‌ها**

1. `Transfer.Create` را طوری تغییر دهید که `reversalOfTransferId` وقتی مقدار دارد، ارز و مبلغ انتقال اصلی را هم بررسی کند. به چه اطلاعاتی نیاز دارید و چرا این بررسی در Application است نه دامنه؟
2. یک متد `Result<Money> Multiply(int factor)` به `Money` اضافه کنید؛ کدام Invariantها ممکن است نقض شوند (سرریز، دقت)؟
3. `Result` را با متد `Map` توسعه دهید و یک زنجیره‌ی سه‌مرحله‌ای بنویسید؛ سپس توضیح دهید چرا از روز اول اضافه نکردیم.
4. در تست‌ها یک بار `result.Error!.Message` را assert کنید و ببینید چرا assert روی `Code` پایدارتر است.
5. یک `TimeProvider` به `Account.Open` تزریق کنید و تست را بازنویسی کنید؛ مزیت و هزینه را بنویسید.
