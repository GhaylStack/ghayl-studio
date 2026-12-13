import { useTranslation } from "react-i18next";
import type { RequestRow } from "@/api/workflows";
import { ErrorBand } from "@/components/list";
import { useWorkflow } from "@/pages/workflows/hooks";

export type StudioField = { english: string; arabic: string; kind: string; value: string | null };
export type Intake = {
  id: string;
  request: RequestRow;
  formId: string | null; fields: StudioField[];
};

export function StudioSummary({ row }: { row: Intake }) {
  const { t, i18n } = useTranslation("workflows");
  const ar = i18n.language.startsWith("ar");
  return <dl className="grid gap-2 text-sm sm:grid-cols-2">
    {row.fields.map(field => <div key={field.english} className="break-words">
      <dt className="text-muted-foreground">{ar ? field.arabic : field.english}</dt>
      <dd><bdi>{field.value ?? t(field.kind === "date" ? "productDate" : "productText")}</bdi></dd>
    </div>)}
  </dl>;
}

export function StudioDetails({ id }: { id: string }) {
  const { t } = useTranslation("workflows");
  const record = useWorkflow<Intake[]>("studio?requestId=" + encodeURIComponent(id));
  if (record.error) return <ErrorBand message={t("forbidden")} />;
  const row = record.data?.[0];
  if (!row) return <p role="status">{t("loading")}</p>;
  return <div className="space-y-2 rounded-lg border p-3">
    <StudioSummary row={row} />
    {!row.formId && <p>{t("productNote")}</p>}
  </div>;
}
