# مقدمة

تنشر الوحدة نموذجًا معتمدًا باللغتين وتتحقق من الإدخالات وفق تعريفات الحقول المعتمدة.

## أول قرار

صمّم حقل نص وحقل تاريخ واطلب اعتمادًا مستقلًا وتحقق من رفض الإدخال الناقص.

اتبع [دليل الاستخدام](product.md) ببيانات تجريبية وراجع [القيود الحالية](known-limitations.md) قبل إدخال سجلات حساسة.

## المستخدمون والصلاحيات

استخدم حساب مقدّم طلب يملك صلاحية سارية في الوحدة وحساب مراجع مستقل بصلاحية `Permissions.Workflows.Approve` ضمن مسار موافقات نشط.

`Permissions.Workflows.Request` · `Permissions.Workflows.ManageDefinitions`

يحتوي مستودع التطوير الخاص على مصدر التطبيق المستقل ويعتمد على النسخة المثبتة من [GhaylStack 1.1.0](https://github.com/GhaylStack/ghaylstack/tree/8de49efb83121816f5842628946ce6a6096fc94b). [GitHub](https://github.com/GhaylStack/ghayl-studio) · [التشغيل السريع](quickstart.md)
