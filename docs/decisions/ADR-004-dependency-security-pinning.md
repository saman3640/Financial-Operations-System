# ADR-004 — پین کردن نسخه‌ی وصله‌شده‌ی `Microsoft.OpenApi`

- **وضعیت:** پذیرفته‌شده
- **تاریخ:** 2026-11-27
- **فاز:** ۰ (کشف در build اولیه)

## زمینه (Context)

اولین `dotnet build` پروژه، با وجود موفقیت، شش هشدار `NU1903` داد:

```
Package 'Microsoft.OpenApi' 2.0.0 has a known high severity vulnerability
GHSA-v5pm-xwqc-g5wc / CVE-2026-49451 (CVSS 7.5)
```

منبع: `Microsoft.AspNetCore.OpenApi 10.0.9` به‌صورت **transitive** نسخه‌ی `Microsoft.OpenApi 2.0.0` را می‌آورد. آسیب‌پذیری در نسخه‌های زیر ۲.۷.۵ (شاخه‌ی ۲.x) و زیر ۳.۵.۴ (شاخه‌ی ۳.x) وجود دارد و اثر آن DoS/Stack Overflow در **parse** سند OpenAPI است.

## تصمیم (Decision)

در پروژه‌ی `FinancialOperations.Api` یک `PackageReference` مستقیم به نسخه‌ی وصله‌شده اضافه شد:

```xml
<PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="10.0.9" />
<!-- پین امنیتی: پچ‌شده برای CVE-2026-49451 (پچ در 2.7.5) -->
<PackageReference Include="Microsoft.OpenApi" Version="2.13.1" />
```

## دلیل (Rationale)

- **تحلیل زنجیره‌ی تأمین (supply chain):** نمی‌توان هشدار high-severity را در یک پروژه‌ی مالی نادیده گرفت، حتی وقتی مسیر آسیب‌پذیری (parse سند غیرقابل‌اعتماد) در این پروژه محتمل نیست. در مصاحبه هم «این هشدار را دیدم و پچ کردم» نشانه‌ی بلوغ است.
- **همان major version (2.x):** کم‌ترین ریسک سازگاری؛ `Microsoft.AspNetCore.OpenApi 10.0.9` حداقل `2.0.0` را می‌خواهد و `2.13.1` آن را برآورده می‌کند.
- **Direct reference به‌جای `NoWarn`:** سرکوب هشدار (مثلاً `<NoWarn>NU1903</NoWarn>`) مشکل را پنهان می‌کند، نه حل. ممنوع است.

## جایگزین‌ها

| جایگزین | ارزیابی |
|---|---|
| نادیده‌گرفتن هشدار | ریسک امنیتی و نشانه‌ی ضعف در مصاحبه — رد شد |
| `NoWarn` کردن NU1903 | پنهان‌کردن مشکل — رد شد |
| ارتقا به شاخه‌ی ۳.x (`3.5.4+`) | تغییر major و ریسک ناسازگاری با `Microsoft.AspNetCore.OpenApi 10.0.9` — رد شد |
| حذف OpenAPI | از دست‌دادن قرارداد API (نیاز فاز ۲) — رد شد |

## پیامدها

**مثبت:** `dotnet build` بدون هشدار و بدون یافته‌ی audit؛ رفتار یکسان در CI (GitLab می‌تواند `dotnet list package --vulnerable` را gate کند).

**منفی:** نسخه‌ی پین‌شده باید در آینده هم‌زمان با ارتقای `Microsoft.AspNetCore.OpenApi` بازبینی شود؛ در غیر این صورت ممکن است دو نسخه‌ی هم‌زمان در درخت وابستگی داشته باشیم (که NuGet در همان major حل می‌کند).

## قواعد اجرایی

- در CI: `dotnet list package --vulnerable --include-transitive` باید خروجی خالی بدهد.
- هر ارتقای پکیج باید با `dotnet build` + تست‌ها همراه باشد (بدون نصب کورکورانه‌ی نسخه‌ی «آخرین»).
- سرکوب هشدارهای امنیتی NuGet در این پروژه ممنوع است.
