# تشغيل غيل ستوديو

## جرّب المثال أولًا

[افتح التجربة التفاعلية](https://ghaylstack.github.io/ghayl-studio/#tour) في المتصفح دون تثبيت أو تسجيل دخول. لتجربتها دون اتصال، [نزّل ملف المصدر ZIP](https://github.com/GhaylStack/ghayl-studio/archive/refs/heads/codex/ghayl-experience.zip) وفكّه في مسار قصير وافتح `site/index.html`. يعمل المثال على بيانات وهمية داخل المتصفح.

## تشغيل التطبيق على جهازك

هذه نسخة تطوير من المصدر. لتشغيل الخادم ولوحتي الإدارة والمؤسسة، استخدم بيئة معزولة وبيانات تجريبية. يحتاج التشغيل الأول إلى اتصال لتنزيل الحزم، وينشئ وحدات تخزين دائمة ويطبّق ترحيلات قاعدة البيانات. احتفظ بنسخة احتياطية من بياناتك ومفاتيحك قبل أي ترقية.

## المتطلبات

.NET SDK 11.0.101 · Node.js 26.14.0 · Docker (Linux)

إذا اخترت Git بدل التنزيل، نفّذ الأمرين الأولين. إذا فككت ملف ZIP فافتح المجلد ونفّذ أوامر الفحص من `dotnet --version`.

```sh
git clone --branch codex/ghayl-experience https://github.com/GhaylStack/ghayl-studio.git
cd ghayl-studio
dotnet --version
node --version
docker info
```

تحقّق من وجود ملف الحل `src/GhaylStudio.slnx` والترحيل `ProductStudioRecords`. إذا غاب أحدهما فتحقق من فرع الإصدار وبصمة الأرشيف قبل التشغيل.

## اختر طريقة تشغيل واحدة

- Windows · `.\run-local.cmd -CheckOnly` → `.\run-local.cmd`
- Linux / macOS · `bash run-local.sh`

افتح رابط لوحة Aspire الظاهر في الطرفية وانتظر اكتمال DbMigrator ثم افتح رابطَي لوحة المؤسسة وواجهة البرمجة من قائمة الموارد. اعتمد المنافذ الفعلية هناك قبل القيم الافتراضية التالية.

| المورد | مثال محلي |
| --- | --- |
| Dashboard | `http://localhost:5174/studio` |
| Admin | `http://localhost:5173` |
| API (HTTPS) | `https://localhost:7030/api/v1/workflows/studio` |
| API (HTTP) | `http://localhost:5030/api/v1/workflows/studio` |

## التحقق من الوصول

استخدم حساب مقدّم طلب يملك صلاحية سارية في الوحدة وحساب مراجع مستقل بصلاحية `Permissions.Workflows.Approve` ضمن مسار موافقات نشط.

`Permissions.Workflows.Request` · `Permissions.Workflows.ManageDefinitions`

افتح لوحة المؤسسة بعد تسجيل الدخول. قد يعيد رابط الواجهة المباشر 401 عند غياب الرمز. عند ظهور 403 راجع صلاحيات المستأجر الحالي. عند غياب الجداول راجع سجل DbMigrator. أوقف المشغّل بمفاتيح Ctrl+C.

[دليل الاستخدام](product.md)

## جرّب نقل نموذج معتمد

اختر إصدارًا منشورًا، ثم افحص توقيع الحزمة ومصدرها في بيئة الاستقبال قبل الاستيراد. راجع الصلاحيات لكل موصل. يتحقق التطبيق من التوقيع قبل فتح مسودة. لا تشمل الحزمة إعدادات الاتصال. راجع الموصلات في الوجهة بصورة مستقلة.

افتح قسم الجولة في الصفحة الرئيسية للمنتج لمقارنة الشاشتين وتجربة المثال دون إرسال بيانات. يتطلب الحفظ في التطبيق تسجيل الدخول والصلاحية المناسبة.

عند التشغيل من المصدر في Linux، تحقّق من نجاح `docker info` و`docker buildx version`. يحتاج بناء صور الخدمات إلى BuildKit. عند اختيار مسار Compose البديل، إذا طلب Compose 2.40.3 قيمة `FSH_API_URL` رغم ضبط `GHAYL_API_URL`، فانسخ قيم العناوين الأربعة ذات البادئة `GHAYL_` إلى نظائرها `FSH_` للأسماء `API_URL` و`ADMIN_URL` و`DASHBOARD_URL` و`S3_PUBLIC_URL` في ملف البيئة المحلي. احتفظ بكلمات المرور والمفاتيح خارج المستودع.
