'''Apply the GhaylStudio feature to a detached 1.1.0 dashboard and Workflows module.'''
from pathlib import Path
import json

module = Path("src/Modules/Workflows/Modules.Workflows")
dashboard = Path("clients/dashboard/src")
staged = {}


def replace(file, anchor, replacement):
    path = dashboard / file[1:] if file.startswith("@") else module / file
    source = staged.get(path, path.read_text(encoding="utf-8"))
    if source.count(replacement) == 1:
        return
    if source.count(anchor) != 1:
        raise RuntimeError(f"Unexpected upstream contents in {path}, wanted one {anchor!r}")
    staged[path] = source.replace(anchor, replacement)


replace("WorkflowsModule.cs", "using GhaylStudio.Modules.Workflows.Features;", '''using GhaylStudio.Modules.Workflows.Features;
using GhaylStudio.Modules.Workflows.Features.v1.CreateIntake;''')

replace("WorkflowsModule.cs", "        group.MapListWorkflowDelegationsEndpoint();", '''        group.MapListWorkflowDelegationsEndpoint();
        group.MapCreateIntakeEndpoint();
        group.MapListIntakesEndpoint();''')

replace("Data/WorkflowsDbContext.cs", "    protected override void OnModelCreating", '''    public DbSet<Intake> Intakes => Set<Intake>();

    protected override void OnModelCreating''')

replace("Data/WorkflowsDbContext.cs", "        base.OnModelCreating(modelBuilder);", '''        IntakeConfiguration.Configure(modelBuilder);
        base.OnModelCreating(modelBuilder);''')

replace("Features/v1/CreateWorkflowRequest/CreateWorkflowRequestCommandHandler.cs", "            var db = writer.Db;", '''            if (string.Equals(command.SourceType?.Trim(), "GhaylStudio", StringComparison.OrdinalIgnoreCase))
                throw WorkflowWriter.Conflict();
            var db = writer.Db;''')

replace("@routes.tsx", "const WorkflowsPage = lazyNamed", '''const StudioPage = lazyNamed(() => import("@/pages/studio/page"), "StudioPage", ["workflows"]);
const WorkflowsPage = lazyNamed''')

replace("@routes.tsx", "          { path: \"workflows/:section/:id?\"", '''          { path: "studio", element: withSuspense(<StudioPage />) },
          { path: "workflows/:section/:id?"''')

replace("@components/layout/nav-data.ts", "      { to: \"/workflows/definitions\"", '''      { to: "/studio", labelKey: "nav.productStudio", icon: workflowIcons.requests, anyPerm: ["Permissions.Workflows.Request", "Permissions.Workflows.ReadStudio"] },
      { to: "/workflows/definitions"''')

replace("@pages/workflows/page.tsx", "import { useWorkflow, useWorkflowWrite }", '''import { StudioDetails } from "@/pages/studio/details";
import { useWorkflow, useWorkflowWrite }''')

replace("@pages/workflows/page.tsx", "    {r.sourceType && <p>", "    {r.sourceType === \"GhaylStudio\" ? <StudioDetails id={id} /> : r.sourceType && <p>")

labels = {
  "productName": [
    "Form studio",
    "استوديو النماذج"
  ],
  "productHelp": [
    "Publish a bilingual form through approval, then select it to capture an entry.",
    "انشر نموذجًا ثنائي اللغة عبر الموافقات ثم اختره لإضافة سجل."
  ],
  "productRetry": [
    "Retry",
    "إعادة المحاولة"
  ],
  "productSave": [
    "Save draft",
    "حفظ المسودة"
  ],
  "productFilter": [
    "Filter recent records",
    "تصفية السجلات الأخيرة"
  ],
  "productScope": [
    "My latest 100 records",
    "آخر ١٠٠ سجل لي"
  ],
  "productPick": [
    "Select an option",
    "اختر أحد الخيارات"
  ],
  "productNoPath": [
    "No eligible approval path is active. Contact your unit administrator.",
    "لا يوجد مسار موافقة نشط ومناسب. تواصل مع مسؤول الوحدة."
  ],
  "productForm": [
    "Approved form",
    "النموذج المعتمد"
  ],
  "productBuilder": [
    "Design a form",
    "تصميم نموذج"
  ],
  "productEn": [
    "English label",
    "التسمية الإنجليزية"
  ],
  "productAr": [
    "Arabic label",
    "التسمية العربية"
  ],
  "productType": [
    "Field type",
    "نوع الحقل"
  ],
  "productDate": [
    "Date",
    "تاريخ"
  ],
  "productText": [
    "Text",
    "نص"
  ],
  "productMore": [
    "Add field",
    "إضافة حقل"
  ],
  "productRemove": [
    "Remove field",
    "إزالة الحقل"
  ],
  "productPreview": [
    "Preview",
    "معاينة"
  ],
  "productNote": [
    "Approval shares field labels and the form title with requesters in the same unit.",
    "تتيح الموافقة لمقدّمي الطلبات في الوحدة نفسها الاطلاع على عنوان النموذج وتسميات الحقول."
  ]
}
for index, language in enumerate(["en-US", "ar-OM"]):
    for catalog in ["common", "workflows"]:
        path = dashboard / "locales" / language / f"{catalog}.json"
        original = path.read_text(encoding="utf-8")
        strings = json.loads(original)
        additions = ({"nav.productStudio": labels["productName"][index]} if catalog == "common"
                     else {key: values[index] for key, values in labels.items()})
        for key, value in additions.items():
            if key in strings and strings[key] != value:
                raise RuntimeError(f"Translation collision {path}: {key}")
        if not additions.keys() <= strings.keys():
            strings.update(additions)
            staged[path] = json.dumps(strings, ensure_ascii=False, indent=2) + "\n"

for path, contents in staged.items():
    path.write_text(contents, encoding="utf-8")
