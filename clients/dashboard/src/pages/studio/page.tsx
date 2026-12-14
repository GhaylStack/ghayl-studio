import { useId, useState } from "react";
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
import { StudioSummary } from "./details";

import { Designer } from "./designer";
import { Exchange } from "./exchange";
import "./studio.css";
import { Grid, Inputs, Preview, selectStyle } from "./renderer";
import { fieldId, bind, blank, type Values, type Intake, type StudioField } from "./model";

function matches(row: Intake, search: string) {
  return [row.request.subject, row.id, ...row.fields.flatMap(f => [f.arabic, f.english, f.value,
    ...f.choices?.filter(c => c.key === f.value).flatMap(c => [c.english, c.arabic]) ?? []])]
    .join(" ").toLowerCase().includes(search.trim().toLowerCase());
}

function template(fields: StudioField[]) {
  const ids = new Map(fields.map(f => [fieldId(f), crypto.randomUUID()]));
  return fields.map(f => ({ ...f, key: ids.get(fieldId(f))!, whenField: f.whenField ? ids.get(f.whenField) : null }));
}

export function StudioPage() {
  const { user, permissionsHydrated } = useAuth();
  const { t } = useTranslation("workflows");
  if (!permissionsHydrated) return <p role="status">{t("loading")}</p>;
  const operate = !!user?.permissions.includes("Permissions.Workflows.Request");
  if (!user || (!operate && !user.permissions.includes("Permissions.Workflows.ReadStudio"))) return <ErrorBand message={t("forbidden")} />;
  return <Workspace key={JSON.stringify([user.tenant, user.id, user.permissions])} operate={operate}
    canBuild={operate && user.permissions.includes("Permissions.Workflows.ManageDefinitions")} />;
}

function Workspace({ canBuild, operate }: { canBuild: boolean; operate: boolean }) {
  const { t, i18n } = useTranslation("workflows");
  const draftFormId = useId();
  const registerTitleId = useId();
  const navigate = useNavigate();
  const paths = useWorkflow<Definition[]>("definitions");
  const rows = useWorkflow<Intake[]>("studio");
  const published = useWorkflow<Intake[]>("studio?published=true");
  const register = useWorkflow<Intake[]>("studio?register=true");
  const write = useWorkflowWrite();
  const [search, setSearch] = useState("");
  const [query, setQuery] = useState("");
  const [key, setKey] = useState(() => crypto.randomUUID());
  const [formId, setFormId] = useState("");
  const [versionId, setVersionId] = useState("");
  const [sourceUnits, setSourceUnits] = useState<Map<string, string>>(new Map());
  const [draft, setDraft] = useState<Intake>();
  const [subject, setSubject] = useState("");
  const [previous, setPrevious] = useState<Intake>();
  const [values, setValues] = useState<Values>(new Map());
  const [fields, setFields] = useState<StudioField[]>(() => [blank()]);
  const ar = i18n.language.startsWith("ar");
  const error = rows.error || paths.error || published.error || register.error;
  if (error) return <div className="studio-workspace space-y-3"><div role="alert"><ErrorBand message={describe(error)} /></div>
    <Button onClick={() => { void rows.refetch(); void paths.refetch(); void published.refetch(); void register.refetch(); }}>{t("productRetry")}</Button></div>;
  if (!rows.data || !paths.data || !published.data || !register.data) return <p role="status">{t("loading")}</p>;
  const forms = published.data.filter(f => !published.data?.some(next => next.previousId === f.id));
  const form = forms.find(r => r.id === formId);
  const base = previous && !previous.formId ? previous : undefined;
  const sourceUnit = fields.map(field => sourceUnits.get(fieldId(field))).find(Boolean);
  const choices = paths.data.filter(path => path.active && (form ? path.unitId === form.request.unitId && path.id === form.request.versionId :
    path.preventSelfApproval && (!base || base.request.unitId === path.unitId) && (!sourceUnit || path.unitId === sourceUnit)));
  const filtered = rows.data.filter(row => matches(row, search));
  const history = published.data.filter(r => r.collectionId === form?.collectionId);
  const entries = register.data.filter(r => r.collectionId === form?.collectionId && matches(r, query));

  function select(id: string, parent?: Intake, design?: StudioField[]) {
    setDraft(undefined);
    setKey(crypto.randomUUID());
    setFormId(id);
    setVersionId("");
    setSourceUnits(new Map());
    setSubject(parent?.request.subject ?? "");
    setPrevious(parent);
    setFields(design ?? [blank()]);
    setValues(new Map(parent?.formId ? parent.fields.map(f => [fieldId(f), f.value ?? ""]) : []));
    setQuery("");
    write.reset();
  }
  return <div className="studio-workspace min-w-0 space-y-5">
    <EntityPageHeader title={t("productName")} icon={workflowIcons.requests} />
    <EntityListCard className="min-w-0 space-y-4 p-4">
      {operate && <p className="text-sm text-muted-foreground">{t("productHelp")}</p>}
      <label className="block">{t("productForm")}
        <select className={selectStyle} value={formId} onChange={e => select(e.target.value)}>
          <option value="">{t(canBuild ? "productBuilder" : "productPick")}</option>
          {forms.map(row => <option key={row.id} value={row.id}>{row.request.subject} · {row.edition}</option>)}
        </select>
      </label>
      {form && canBuild && <div className="flex flex-wrap gap-2">
        <Button variant="outline" onClick={() => select("", form, form.fields)}>{t("productEdit")}</Button>
        <Button variant="outline" onClick={() => select("", undefined, template(form.fields))}>{t("productTemplate")}</Button>
        {history.filter(h => h.id !== form.id).map(h => <Button key={h.id} variant="outline"
          onClick={() => select("", form, h.fields)}>{t("productRestore")} · {h.edition}</Button>)}
      </div>}
      {operate && (form || (!formId && canBuild)) && <div key={key} className="grid min-w-0 gap-4 sm:grid-cols-2">
        <form id={draftFormId} className="grid min-w-0 gap-4 sm:col-span-2 sm:grid-cols-2" onSubmit={event => {
          event.preventDefault();
          const data = new FormData(event.currentTarget);
          const body = { submissionKey: draft?.draftKey ?? key, expectedRevision: draft?.request.revision, subject, versionId: data.get("versionId"), previousId: previous?.id ?? null,
            formId: form?.id ?? null, fields: form ? bind(form.fields, values).map(({ shown, ...f }) => ({ ...f, value: shown ? f.value : null })) : fields };
          write.mutate({ path: "studio", body }, { onSuccess: id => navigate("/workflows/requests/" + id) });
        }}>
          {form ? <Inputs fields={form.fields} values={values} change={setValues} ar={ar}
            rows={rows.data.filter(r => r.request.unitId === form.request.unitId)} /> : <>
            {base && <div className="sm:col-span-2"><h2>{t("productPrevious")} · {base.edition}</h2><StudioSummary row={base} /></div>}
            <Designer fields={fields} update={setFields} forms={forms} base={base} />
          </>}
        </form>
        {!form && <Preview fields={fields} />}
        <label>{t("subject")}<Input form={draftFormId} name="subject" value={subject} onChange={e => setSubject(e.target.value)} required dir="auto" maxLength={240} /></label>
        <label>{t("definitions")}<select className={selectStyle} form={draftFormId} name="versionId" required
          value={draft?.request.versionId ?? versionId} onChange={e => setVersionId(e.target.value)}>
          <option value="">{t("productPick")}</option>
          {choices.filter(p => !draft || draft.request.versionId === p.id).map(path => <option key={path.id} value={path.id}>{path.name} · {path.version}</option>)}
        </select></label>
        <div className="space-y-2 sm:col-span-2">
          {sourceUnit && <p role="status">{t("productSourceUnit")}</p>}
          {!choices.length && <p role="status">{t("productNoPath")}</p>}
          {write.error && <div role="alert"><ErrorBand message={describe(write.error)} /></div>}
          <Button type="submit" form={draftFormId} disabled={write.isPending || !choices.length || (!form && !canBuild)}>{t("productSave")}</Button>
        </div>
      </div>}
    </EntityListCard>
    {canBuild && !draft && !base && <Exchange key={key + versionId} formId={form?.id} versionId={versionId}
      add={fields.length < 12 ? options => {
        const path = choices.find(item => item.id === versionId);
        if (!path) return;
        const field = { ...blank(), kind: "choice", choices: options };
        setSourceUnits(new Map(sourceUnits).set(fieldId(field), path.unitId));
        setFields([...fields, field]);
      } : undefined} />}
    {form && <EntityListCard className="min-w-0 space-y-3 p-4">
      <h2 id={registerTitleId}>{t("productRegister")} · {form.request.subject}</h2>
      <label className="block">{t("productSearch")}<Input type="search" value={query} onChange={e => setQuery(e.target.value)} /></label>
      <Grid titleId={registerTitleId} fields={form.fields.filter(f => !f.hideFromRegister)} records={entries.map(r => r.fields)} ar={ar} />
      {!entries.length && <p role="status">{t("empty")}</p>}
    </EntityListCard>}
    {operate && <EntityListCard className="space-y-3 p-4">
      <h2 className="font-medium">{t("productScope")}</h2>
      <label className="block">{t("productFilter")}<Input type="search" value={search} onChange={event => setSearch(event.target.value)} /></label>
      {!filtered.length && <p role="status">{t("empty")}</p>}
      {filtered.map(row => <div key={row.id}><Link className="block space-y-1 border-t py-3" key={row.id} to={"/workflows/requests/" + row.request.id}>
        <div className="flex flex-wrap justify-between gap-2"><strong><bdi>{row.request.subject}</bdi></strong><span>{t(row.request.status)}</span></div>
        <StudioSummary row={row} />
      </Link>
        {row.draftKey && (row.formId ? forms.some(f => f.id === row.formId) : canBuild) &&
          (!row.previousId || [...published.data!, ...rows.data!].some(r => r.id === row.previousId)) &&
          <Button variant="outline" onClick={() => {
            select(row.formId ?? "", [...published.data!, ...rows.data!].find(r => r.id === row.previousId), row.fields);
            setSubject(row.request.subject);
            setDraft(row);
            setValues(new Map(row.fields.map(f => [fieldId(f), f.value ?? ""])));
          }}>{t("productResume")}</Button>}
        {row.formId && row.request.status === "Approved" && forms.some(f => f.collectionId === row.collectionId) &&
          !rows.data?.some(r => r.previousId === row.id && r.request.status === "Approved") &&
          <Button variant="outline" onClick={() => select(forms.find(f => f.collectionId === row.collectionId)!.id, row)}>{t("productCorrect")}</Button>}
      </div>)}
    </EntityListCard>}
  </div>;
}
