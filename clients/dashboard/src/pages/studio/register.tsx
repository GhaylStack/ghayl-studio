import { useEffect, useId, useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { useTranslation } from "react-i18next";
import { useAuth } from "@/auth/use-auth";
import { EntityListCard, ErrorBand } from "@/components/list";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { apiFetch } from "@/lib/api-client";
import { Grid } from "./renderer";
import { fieldId, type Intake, type StudioField } from "./model";

type RegisterPage = { rows: StudioField[][]; total: number; pageSize: number };

export function StudioRegister({ form }: { form: Intake }) {
  const { t, i18n } = useTranslation("workflows");
  const { user } = useAuth();
  const title = useId();
  const [input, setInput] = useState("");
  const [search, setSearch] = useState("");
  const [field, setField] = useState("");
  const columns = form.fields.filter(f => !f.hideFromRegister);
  const ar = i18n.language.startsWith("ar");
  const [page, setPage] = useState(1);
  const waiting = search !== input.trim();
  useEffect(() => {
    const timeout = setTimeout(() => setSearch(input.trim()), 300);
    return () => clearTimeout(timeout);
  }, [input]);
  const body = { unitId: form.request.unitId, collectionId: form.collectionId, search, page, fieldKey: field || undefined };
  const result = useQuery({
    queryKey: ["workflows", "studio-register", user?.tenant, user?.id, body],
    enabled: !waiting,
    gcTime: 0,
    retry: false,
    queryFn: ({ signal }) => apiFetch<RegisterPage>("/api/v1/workflows/studio/register/search",
      { method: "POST", body: JSON.stringify(body), signal }),
  });
  const busy = waiting || result.isFetching;
  const data = busy || result.error ? undefined : result.data;
  return <EntityListCard className="min-w-0 space-y-3 p-4">
    <h2 id={title}>{t("productRegister")} · {form.request.subject}</h2>
    <p className="text-sm text-muted-foreground">{t(field ? "registerColumnHelp" : "registerRecorded")}</p>
    <div className="grid gap-3 sm:grid-cols-2">
      <label className="min-w-0">{t("registerColumn")}
        <select className="block w-full rounded-md border bg-background p-2 text-foreground"
          value={field} onChange={event => { setField(event.target.value); setPage(1); }}>
          <option value="">{t("registerAll")}</option>
          {columns.map(f => <option key={fieldId(f)} value={fieldId(f)} dir="auto">{ar ? f.arabic : f.english}</option>)}
        </select>
      </label>
      <label className="min-w-0">{t("productSearch")}
        <Input dir="auto" type="search" maxLength={200} value={input}
          onChange={event => { setInput(event.target.value); setPage(1); }} />
      </label>
    </div>
    {busy && <p role="status">{t("loading")}</p>}
    {!busy && result.error && <div role="alert">
      <ErrorBand message={t("registerError")} />
      <Button type="button" onClick={() => void result.refetch()}>{t("productRetry")}</Button>
    </div>}
    {data && <>
      <Grid recorded titleId={title} fields={columns} records={data.rows} ar={ar} />
      {!data.rows.length && <p role="status">{t("empty")}</p>}
      <div className="flex flex-wrap items-center gap-3">
        <span role="status">{t("registerCount", { total: data.total, page })}</span>
        <Button type="button" variant="outline" disabled={page === 1}
          onClick={() => setPage(page - 1)}>{t("registerBack")}</Button>
        <Button type="button" variant="outline" disabled={page * data.pageSize >= data.total}
          onClick={() => setPage(page + 1)}>{t("registerNext")}</Button>
      </div>
    </>}
  </EntityListCard>;
}
