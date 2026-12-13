import { useTranslation } from "react-i18next";
import type { RequestRow } from "@/api/workflows";
import { ErrorBand } from "@/components/list";
import { useWorkflow } from "@/pages/workflows/hooks";

export type Option = { english: string; arabic: string; key: string };
export type StudioField = {
  english: string; arabic: string; kind: string; value: string | null;
  key: string | null; required: boolean; choices?: Option[] | null;
  whenField?: string | null; whenValue?: string | null; relatedCollection?: string | null;
};
export const fieldId = (f: StudioField) => f.key ?? f.english;
export const display = (f: StudioField, ar: boolean) =>
  f.choices?.find(c => c.key === f.value)?.[ar ? "arabic" : "english"] ?? f.value ?? "—";
export type Intake = {
  id: string; draftKey?: string; previousId: string | null; collectionId: string; edition: number;
  request: RequestRow;
  formId: string | null; fields: StudioField[];
};

export function StudioSummary({ row }: { row: Intake }) {
  const { t, i18n } = useTranslation("workflows");
  const ar = i18n.language.startsWith("ar");
  return <dl className="grid gap-2 text-sm sm:grid-cols-2">
    {row.fields.map(field => <div key={field.english} className="break-words">
      <dt className="text-muted-foreground">{ar ? field.arabic : field.english}</dt>
      <dd><bdi>{row.formId ? display(field, ar) : <>
        {t(field.kind === "date" ? "productDate" : field.kind === "choice" ? "productChoice" :
          field.kind === "reference" ? "productReference" : "productText")} · {t(field.required ? "productRequired" : "productOptional")}
        {field.choices?.map(c => <span key={c.key}> · {c.english} / {c.arabic}</span>)}
        {field.whenField && <span> · {t("productWhen")} {row.fields.find(f => fieldId(f) === field.whenField)?.choices?.find(c => c.key === field.whenValue)?.[ar ? "arabic" : "english"]}</span>}
      </>}</bdi></dd>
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
    {!row.formId && row.previousId && <Comparison row={row} />}
    {(row.formId || !row.previousId) && <StudioSummary row={row} />}
    {!row.formId && <p>{t("productNote")}</p>}
  </div>;
}

function Comparison({ row }: { row: Intake }) {
  const { t } = useTranslation("workflows");
  const baseline = useWorkflow<Intake[]>("studio?requestId=" + encodeURIComponent(row.request.id) + "&baseline=true");
  const original = baseline.data?.[0];
  return <div className="grid gap-3 lg:grid-cols-2">
    <section><h3>{t("productPrevious")}</h3>{original ? <StudioSummary row={original} /> :
      <p role="status">{t(baseline.error ? "forbidden" : "loading")}</p>}</section>
    <section><h3>{t("productEdit")}</h3><StudioSummary row={row} /></section>
  </div>;
}
