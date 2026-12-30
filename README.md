# نظام تحويل العملات - Currency Converter
مشروع البرمجة المرئية (C# Windows Forms, .NET Framework).
بيانات الدخول: Admin / 123

## الأصناف (Classes)
- LoginForm: شاشة تسجيل الدخول.
- MainForm: الشاشة الرئيسية والقائمة الجانبية.
- DayRates: أسعار يوم واحد.
- IRateLoader / JsonRateLoader: قراءة ملفات JSON والتحقق منها.
- RateArchive: أرشيف الأيام مرتب حسب التاريخ.
- BaseScreen: صنف مجرد ترث منه كل الشاشات.
- PricesScreen, ConvertScreen, FavoritesScreen, HistoryScreen: شاشات النظام.
- CurrencyService: حساب التحويل.
- FavoriteStore: المفضلة (بالذاكرة فقط).

## مبادئ OOP
- الوراثة: الشاشات ترث من BaseScreen.
- تعدد الأشكال: كل شاشة تعيد تعريف Title.
- التجريد: BaseScreen صنف abstract.
- الواجهة: IRateLoader.
- التغليف: حقول private وخصائص private set.

## تراكيب البيانات
- Dictionary: العملة وسعرها.
- SortedList: الأيام مرتبة زمنياً.
- `List<Tuple>`: أزواج المفضلة.
- List: نقاط الرسم البياني.

## حالات الاختبار (النتيجة المتوقعة)
1. كلمة مرور خاطئة: رسالة خطأ ولا يفتح النظام.
2. سعر ILS بتاريخ 2026-12-01 هو 3.2482 وبتاريخ 2026-12-05 هو 3.2839.
3. تحويل 100 USD إلى ILS بأحدث سعر: 328.3900.
4. إضافة نفس الزوج للمفضلة مرتين: صف واحد.
5. الرسم لـ ILS من 01 إلى 05: خمس نقاط وأعلى سعر 3.2904.
6. مبلغ سالب: لا يتم التحويل.

## المصادر
- Claude (مساعد ذكاء اصطناعي من Anthropic): المساعدة في كتابة الكود وشرحه.
