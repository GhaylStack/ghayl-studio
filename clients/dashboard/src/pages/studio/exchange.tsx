import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { useTranslation } from "react-i18next";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { apiFetch } from "@/lib/api-client";
import { readWorkflow, writeWorkflow } from "@/api/workflows";
import { selectStyle } from "./renderer";
import type { Option } from "./model";

type Source = { id: string; kind: "Postgres" | "Https" };
type Bundle = { payload: string; signature: string };

export function Exchange({ formId, versionId, add }: {
  formId?: string; versionId: string; add?: (choices: Option[]) => void;
}) {
  const { t } = useTranslation("workflows");
  const navigate = useNavigate();
  const [busy, setBusy] = useState(false);
  const [failed, setFailed] = useState(false);
  const [file, setFile] = useState<File>();
  const [sources, setSources] = useState<Source[]>();
  const [source, setSource] = useState("");
  const [rows, setRows] = useState<Option[]>();
  async function run(action: () => Promise<void>) {
    setFailed(false);
    setBusy(true);
    try { await action(); }
    catch { setFailed(true); }
    finally { setBusy(false); }
  }

  return <details className="min-w-0 space-y-3 rounded-lg border p-3">
    <summary className="cursor-pointer font-medium">{t("productExchange")}</summary>
    {formId ? <>
      <p>{t("productExportHelp")}</p>
      <Button type="button" disabled={busy} onClick={() => run(async () => {
        const bundle = await readWorkflow<Bundle>("studio/export?formId=" + encodeURIComponent(formId));
        const anchor = document.createElement("a");
        anchor.download = "studio-" + formId + ".json";
        anchor.href = URL.createObjectURL(new Blob([JSON.stringify(bundle)], { type: "application/json" }));
        anchor.click();
        setTimeout(() => URL.revokeObjectURL(anchor.href), 1000);
      })}>{t("productExport")}</Button>
    </> : !versionId ? <p>{t("productChoosePath")}</p> : <>
      <p>{t("productImportHelp")}</p>
      <label className="block">{t("productBundle")}
        <Input type="file" accept="application/json,.json" disabled={busy}
          onChange={event => setFile(event.target.files?.[0])} />
      </label>
      <Button type="button" disabled={busy || !file} onClick={() => run(async () => {
        if (!file || file.size > 180000) throw Error();
        const bundle: unknown = JSON.parse(await file.text());
        const id = await writeWorkflow({ path: "studio/import", body: { versionId, bundle } });
        navigate("/workflows/requests/" + id);
      })}>{t("productImport")}</Button>
      <hr />
      <p>{t("productLookupHelp")}</p>
      <Button type="button" variant="outline" disabled={busy} onClick={() => run(async () => {
        setRows(undefined);
        setSource("");
        setSources(undefined);
        setSources(await readWorkflow<Source[]>("studio/sources?versionId=" + encodeURIComponent(versionId)));
      })}>{t("productSources")}</Button>
      {sources && (!sources.length ? <p role="status">{t("empty")}</p> : <>
        <label className="block">{t("productSource")}
          <select className={selectStyle} disabled={busy} value={source}
            onChange={e => { setSource(e.target.value); setRows(undefined); }}>
            <option value="">{t("productPick")}</option>
            {sources.map(s => <option key={s.id} value={s.id}>{s.id} · {s.kind}</option>)}
          </select>
        </label>
        <Button type="button" variant="outline" disabled={busy || !source} onClick={() => run(async () => {
          setRows(undefined);
          setRows(await apiFetch<Option[]>("/api/v1/workflows/studio/lookup", {
            method: "POST", body: JSON.stringify({ versionId, source })
          }));
        })}>{t("productLookup")}</Button>
      </>)}
      {rows && <>
        <div className="overflow-x-auto">
          <table aria-label={source} className="w-full text-start text-sm">
            <thead><tr><th scope="col">{t("productKey")}</th><th scope="col">{t("productEn")}</th><th scope="col">{t("productAr")}</th></tr></thead>
            <tbody>{rows.map(row => <tr key={row.key}>
              <td><bdi>{row.key}</bdi></td><td lang="en">{row.english}</td><td lang="ar">{row.arabic}</td>
            </tr>)}</tbody>
          </table>
        </div>
        {add && <Button type="button" variant="outline" onClick={() => { add(rows); setRows(undefined); }}>
          {t("productBind")}
        </Button>}
      </>}
    </>}
    {busy && <p role="status">{t("loading")}</p>}
    {failed && <p role="alert">{t("productExchangeFailed")}</p>}
  </details>;
}
