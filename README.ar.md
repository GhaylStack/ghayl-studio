# غيل ستوديو

[English](README.md) · [GitHub](https://github.com/GhaylStack/ghayl-studio) · [Actions](https://github.com/GhaylStack/ghayl-studio/actions)

تنشر الوحدة نموذجًا معتمدًا باللغتين وتتحقق من الإدخالات وفق تعريفات الحقول المعتمدة.

**نسخة تطوير خاصة** · بناء التطبيقات الداخلية · `/studio`

## التشغيل المحلي

استخدم نسخة المصدر المجهزة التي تتضمن الحل والترحيل. ثبّت حزمة تطوير ‎.NET بالإصدار 11.0.101 وNode.js بالإصدار 26.14.0 وشغّل Docker بحاويات لينكس.

- Windows · `.\run-local.cmd`
- Bash · `bash run-local.sh`
- رابط لوحة المؤسسة الافتراضي · `http://localhost:5174/studio` · راجع المنفذ المخصص في Aspire.

استخدم حساب مقدّم طلب يملك صلاحية سارية في الوحدة وحساب مراجع مستقل بصلاحية `Permissions.Workflows.Approve` ضمن مسار موافقات نشط.

`Permissions.Workflows.Request` · `Permissions.Workflows.ManageDefinitions`

## أول تجربة

صمّم حقل نص وحقل تاريخ واطلب اعتمادًا مستقلًا وتحقق من رفض الإدخال الناقص.

صمّم من حقل واحد إلى ١٢ حقلًا نصيًا أو تاريخيًا أو للاختيار أو الربط. يُطبّق نطاق الوحدة قبل حد المئة، ويقتصر بحث اللوحة على الصفحة المحمّلة. تنشئ استعادة التخطيط إصدارًا متوافقًا جديدًا. لا يدعم ستوديو التراجع المتلف للبيانات أو تشغيل الشيفرة أو استعلامات SQL المباشرة أو الموصلات الخارجية أو التصميم العام للصفحات.

## الدليل

[مقدمة](docs/ar/introduction.md) · [التشغيل السريع](docs/ar/quickstart.md) · [دليل الاستخدام](docs/ar/product.md) · [المعمارية](docs/ar/architecture.md) · [التطوير](docs/ar/development.md) · [الاختبارات](docs/ar/testing.md) · [النشر](docs/ar/deployment.md) · [القيود المعروفة](docs/ar/known-limitations.md) · [خطة التطوير](docs/ar/roadmap.md)

لبناء الدليل المحلي استخدم `npm install --ignore-scripts` ثم `npm run docs:build`. افتح `site/index.html`.

[دراسة المنافسين](docs/research/competitors.md) · [حالة التحقق](docs/TEST-EVIDENCE.md) · [GhaylStack 1.1.0](https://github.com/GhaylStack/ghaylstack/tree/8de49efb83121816f5842628946ce6a6096fc94b)

احتفظ بالرخصة الأصلية وملف الإشعارات وإشعارات الأطراف الأخرى وتراخيص الخطوط عند توزيع المصدر.
