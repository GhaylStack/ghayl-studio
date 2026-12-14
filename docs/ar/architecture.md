# المعمارية

تستدعي لوحة المؤسسة مسارات بإصدارات محددة داخل تطبيق واحد مقسّم إلى وحدات ASP.NET Core.

## مسار الطلب

1. `/studio` → `clients/dashboard/src/pages/studio/page.tsx`
2. `GET /api/v1/workflows/studio` · `POST /api/v1/workflows/studio`
3. `src/Modules/Workflows/Modules.Workflows` → `WorkflowsDbContext` → PostgreSQL 18.7

مرّر معرّف الطلب في معامل الاستعلام requestId لقراءة سجل واحد وفق الصلاحيات. · `GET /api/v1/workflows/studio?published=true`

## الصلاحيات والتخزين

`Permissions.Workflows.Request` · `Permissions.Workflows.ManageDefinitions`

استخدم حساب مقدّم طلب يملك صلاحية سارية في الوحدة وحساب مراجع مستقل بصلاحية `Permissions.Workflows.Approve` ضمن مسار موافقات نشط.

يُحفظ السجل وطلب الموافقة ضمن معاملة واحدة بمرجع مقيّد بالمستأجر. يحدّد مفتاح الإرسال المسودة المقصودة، وتعيد المحاولة المطابقة المعرّف نفسه بينما يُرفض تغيير المحتوى بالمفتاح نفسه.

يشترك الخادم وDbMigrator في تسجيل الوحدات. نفّذ الترحيلات عبر DbMigrator واستخدم مشاريع العقود للمراجع بين الوحدات.

[GitHub](https://github.com/GhaylStack/ghayl-studio/tree/preview/src/Modules/Workflows) · [التطوير](development.md)
