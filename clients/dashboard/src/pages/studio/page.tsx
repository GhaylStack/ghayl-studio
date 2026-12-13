import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useTranslation } from "react-i18next";
import type { Definition } from "@/api/workflows";
import { useAuth } from "@/auth/use-auth";
import { EntityListCard, EntityPageHeader, ErrorBand } from "@/components/list";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { workflowIcons } from "@/components/workflow-icons";
import { describe } from "@/lib/list-helpers";
import { useWorkflow, useWorkflowWrite } from "@/pages/workflows/hooks";
import { StudioSummary, type Intake, type StudioField } from "./details";

const selectStyle = "block w-full rounded-md border bg-background p-2 text-foreground";

export function StudioPage() {
  const { user, permissionsHydrated } = useAuth();
  const { t } = useTranslation("workflows");
  if (!permissionsHydrated) return <p role="status">{t("loading")}</p>;
  if (!user?.permissions.includes("Permissions.Workflows.Request")) return <ErrorBand message={t("forbidden")} />;
  return <Workspace key={JSON.stringify([user.tenant, user.id])} canBuild={user.permissions.includes("Permissions.Workflows.ManageDefinitions")} />;
}

function Workspace({ canBuild }: { canBuild: boolean }) {
  const { t, i18n } = useTranslation("workflows");
  const navigate = useNavigate();
  const paths = useWorkflow<Definition[]>("definitions");
  const rows = useWorkflow<Intake[]>("studio");
  const write = useWorkflowWrite();
  const [search, setSearch] = useState("");
  const [key] = useState(() => crypto.randomUUID());
  const published = useWorkflow<Intake[]>("studio?published=true");
  const [formId, setFormId] = useState("");
  const [fields, setFields] = useState<StudioField[]>([{ english: "", arabic: "", kind: "text", value: null }]);
  const form = published.data?.find(r => r.id === formId);
  const ar = i18n.language.startsWith("ar");
  const change = (i: number, patch: Partial<StudioField>) => setFields(old => old.map((field, index) =>
    i === index ? { ...field, ...patch } : field));
  const error = rows.error || paths.error || published.error;
  if (error) return <div><ErrorBand message={describe(error)} />
    <Button onClick={() => { void rows.refetch(); void paths.refetch(); void published.refetch(); }}>{t("productRetry")}</Button></div>;
  if (!rows.data || !paths.data || !published.data) return <p role="status">{t("loading")}</p>;
  const choices = paths.data.filter(path => path.active && (form ? path.unitId === form.request.unitId : path.preventSelfApproval));
  const filtered = rows.data.filter(row => [row.request.subject, row.id, ...row.fields.flatMap(f => [f.arabic, f.english, f.value])]
    .join(" ").toLowerCase().includes(search.trim().toLowerCase()));
  return <div className="space-y-5">
    <EntityPageHeader title={t("productName")} icon={workflowIcons.requests} />
    <EntityListCard className="space-y-4 p-4">
      <p className="text-sm text-muted-foreground">{t("productHelp")}</p>
      <form className="grid gap-4 sm:grid-cols-2" onSubmit={event => {
        event.preventDefault();
        const data = new FormData(event.currentTarget);
        const body = { submissionKey: key, subject: data.get("subject"), versionId: data.get("versionId"),
          formId: form?.id ?? null,
          fields: form ? form.fields.map((field, i) => ({ ...field, value: data.get("value" + i) })) : fields };
        write.mutate({ path: "studio", body }, { onSuccess: id => navigate("/workflows/requests/" + id) });
      }}>
        <label className="sm:col-span-2">{t("productForm")}
          <select className={selectStyle} value={formId} onChange={event => setFormId(event.target.value)}>
            <option value="">{t(canBuild ? "productBuilder" : "productPick")}</option>
            {published.data.map(row => <option key={row.id} value={row.id}>{row.request.subject}</option>)}
          </select>
        </label>
        {form ? form.fields.map((field, i) => <label key={form.id + i}>{ar ? field.arabic : field.english}
          <Input name={"value" + i} required maxLength={300} type={field.kind} dir="auto" /></label>)
          : canBuild && <div className="space-y-3 sm:col-span-2">
            <p>{t("productNote")}</p>
            {fields.map((field, i) => <fieldset key={i} className="grid gap-2 rounded-lg border p-3 md:grid-cols-3">
              <label>{t("productEn")}<Input required maxLength={60} dir="ltr" value={field.english}
                onChange={event => change(i, { english: event.target.value })} /></label>
              <label>{t("productAr")}<Input required maxLength={60} dir="rtl" value={field.arabic}
                onChange={event => change(i, { arabic: event.target.value })} /></label>
              <label>{t("productType")}<select className={selectStyle} value={field.kind} onChange={event => change(i, { kind: event.target.value })}>
                <option value="text">{t("productText")}</option><option value="date">{t("productDate")}</option>
              </select></label>
              {fields.length > 1 && <Button type="button" variant="outline" onClick={() => setFields(fields.filter((_, j) => j !== i))}>{t("productRemove")}</Button>}
            </fieldset>)}
            <Button type="button" disabled={fields.length >= 12} variant="outline"
              onClick={() => setFields([...fields, { english: "", arabic: "", kind: "text", value: null }])}>{t("productMore")}</Button>
            <h2 className="font-medium">{t("productPreview")}</h2>
            {fields.map((field, i) => <label className="block" key={i}>{ar ? field.arabic : field.english}<Input disabled type={field.kind} /></label>)}
          </div>}
        
        <label>{t("subject")}<Input name="subject" required dir="auto" maxLength={240} /></label>
        <label>{t("definitions")}<select className={selectStyle} name="versionId" required defaultValue="">
          <option value="">{t("productPick")}</option>
          {choices.map(path => <option key={path.id} value={path.id}>{path.name} · {path.version}</option>)}
        </select></label>
        <div className="space-y-2 sm:col-span-2">
          {!choices.length && <p role="status">{t("productNoPath")}</p>}
          {write.error && <ErrorBand message={describe(write.error)} />}
          <Button disabled={write.isPending || !choices.length || (!form && !canBuild)}>{t("productSave")}</Button>
        </div>
      </form>
    </EntityListCard>
    <EntityListCard className="space-y-3 p-4">
      <h2 className="font-medium">{t("productScope")}</h2>
      <label className="block">{t("productFilter")}<Input type="search" value={search} onChange={event => setSearch(event.target.value)} /></label>
      {!filtered.length && <p role="status">{t("empty")}</p>}
      {filtered.map(row => <Link className="block space-y-1 border-t py-3" key={row.id} to={"/workflows/requests/" + row.request.id}>
        <div className="flex flex-wrap justify-between gap-2"><strong><bdi>{row.request.subject}</bdi></strong><span>{t(row.request.status)}</span></div>
        <StudioSummary row={row} />
      </Link>)}
    </EntityListCard>
  </div>;
}
