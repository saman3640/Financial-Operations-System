# ADR-003 — انتخاب Mediator: MediatR یا انتزاع کوچک داخلی

- **وضعیت:** پیشنهادی (تصمیم نهایی در فاز ۵)
- **تاریخ:** 2026-11-27
- **فاز:** ۰ (ثبت شد)، ۵ (اجرا)

## زمینه (Context)

پروژه به CQRS و «الگوی Mediator» نیاز دارد. گزینه‌ی آشنا `MediatR` است، اما از نسخه‌ی ۱۲ به بعد مدل لایسنس تجاری/اشتراکی دارد (Reciprocal Public License پیشین کنار گذاشته شد و نسخه‌های جدید نیازمند خرید لایسنس برای استفاده‌ی تجاری‌اند). برای یک پروژه‌ی آموزشی، استفاده‌ی شخصی معمولاً در محدوده‌ی لایسنس آزاد است، اما **باید پیش از افزودن، شرایط همان نسخه بررسی و مستند شود** — و پروژه نباید به کتابخانه‌ای وابسته شود که انتقال آن به محیط سازمانی مشکل داشته باشد.

## تصمیم (Decision)

1. تا فاز ۵ هیچ پکیج mediator اضافه نمی‌شود.
2. در شروع فاز ۵، شرایط لایسنس نسخه‌ی جاری MediatR و سازگاری آن با .NET 10 بررسی و در همین ADR به‌روزرسانی می‌شود.
3. اگر لایسنس برای سناریوی پروژه مناسب باشد → MediatR.
4. در غیر این صورت → یک انتزاع کوچک و مستند داخلی با همین امضاهای ضروری:

```csharp
public interface IRequest<out TResponse>;
public interface IRequestHandler<in TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}
public interface ISender
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}
```

همراه با pipeline ساده برای Validation/Logging/Idempotency و ثبت خودکار handlerها در DI.

## دلیل (Rationale)

- **CQRS و «یک handler برای هر Use Case» به mediator وابسته نیست**؛ Handler می‌تواند یک کلاس معمولی باشد که با DI تزریق می‌شود. MediatR فقط dispatch را راحت می‌کند.
- **ریسک وابستگی خارجی:** تصمیم لایسنس باید آگاهانه و مستند باشد، نه اتفاقی.
- **آموزش:** نوشتن یک mediator کوچک (حدود ۱۰۰ خط) درک واقعی از pipeline behavior و dispatch می‌دهد — چیزی که در مصاحبه ارزش دارد.
- **ضدالگوی مورد پرهیز:** ساختن فریم‌ورک خانگی بزرگ. اگر انتزاع داخلی بیشتر از چند فایل شود، برگشت به MediatR گزینه‌ی درست است.

## جایگزین‌ها

| جایگزین | ارزیابی |
|---|---|
| MediatR (نسخه‌ی مناسب لایسنس) | بالغ، pipeline behavior آماده، شناخته‌شده در بازار کار |
| انتزاع کوچک داخلی | کنترل کامل، بدون ریسک لایسنس، حجم کم، آموزشی |
| Wolverine / MassTransit mediator | برای این پروژه overkill؛ MassTransit هم مدل لایسنس خودش را دارد |
| فراخوانی مستقیم سرویس‌ها بدون mediator | ساده‌ترین، اما pipeline (اعتبارسنجی/لاگ/idempotency) باید دستی تکرار شود |

## پیامدها

- **مثبت:** تصمیم لایسنس شفاف؛ هزینه‌ی مهاجرت پایین چون فقط `ISender` در لایه‌ی API استفاده می‌شود.
- **منفی:** انتزاع داخلی featureهای آماده‌ی MediatR (notification، stream، behaviorهای توکار) را ندارد؛ در صورت نیاز باید کوچک و مستند اضافه شود.
- **قاعده‌ی خروج:** اگر تعداد انتزاع‌های داخلی از ~۵ فایل گذشت، این ADR بازنگری می‌شود.
