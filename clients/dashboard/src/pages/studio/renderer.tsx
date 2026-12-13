import { useState } from "react";
import { useTranslation } from "react-i18next";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { display, fieldId, type Intake, type StudioField } from "./details";

export const selectStyle = "block w-full min-w-0 rounded-md border bg-background p-2 text-foreground";
export type Values = Map<string, string>;
export function bind(fields: StudioField[], values: Values) {
  const visible = new Map<string, string | null>();
  return fields.map(f => {
    const shown = !f.whenField || visible.get(f.whenField) === f.whenValue;
    const value = shown ? values.get(fieldId(f)) || null : null;
    visible.set(fieldId(f), value);
    return { ...f, value, shown };
  });
}

export function Inputs({ fields, values, change, rows, ar, preview = false }: {
  fields: StudioField[]; values: Values; change: (v: Values) => void; rows: Intake[]; ar: boolean; preview?: boolean;
}) {
  const { t } = useTranslation("workflows");
  return <div lang={ar ? "ar" : "en"} dir={ar ? "rtl" : "ltr"} className="grid min-w-0 gap-3 sm:col-span-2 sm:grid-cols-2">
    {bind(fields, values).map(f => {
      if (!f.shown) return null;
      const id = fieldId(f);
      function update(value: string) {
        const next = new Map(values).set(id, value);
        for (const item of bind(fields, next)) if (!item.shown) next.delete(fieldId(item));
        change(next);
      }
      return <label key={id} className="min-w-0 break-words">
        {ar ? f.arabic : f.english} {f.required && "*"}
        {f.kind === "choice" || f.kind === "reference" ?
          <select required={f.required && !preview} className={selectStyle} value={f.value ?? ""} onChange={e => update(e.target.value)}>
            <option value="">{t("productPick")}</option>
            {f.kind === "choice" ? f.choices?.map(c => <option key={c.key} value={c.key}>{ar ? c.arabic : c.english}</option>) :
              preview ? <option value="00017">00017</option> : rows.filter(r => r.formId && r.collectionId === f.relatedCollection &&
                r.request.status === "Approved").map(r => <option key={r.id} value={r.id}>{r.request.subject}</option>)}
          </select> :
          <Input type={f.kind} maxLength={300} required={f.required && !preview} value={f.value ?? ""} dir="auto" onChange={e => update(e.target.value)} />}
      </label>;
    })}
  </div>;
}

export function Grid({ fields, records, ar }: { fields: StudioField[]; records: StudioField[][]; ar: boolean }) {
  return <div className="overflow-x-auto" tabIndex={0} dir={ar ? "rtl" : "ltr"}>
    <table className="w-full text-start text-sm">
      <thead className="bg-muted"><tr>{fields.map(f => <th scope="col" className="p-2 text-start" key={fieldId(f)}>{ar ? f.arabic : f.english}</th>)}</tr></thead>
      <tbody>{records.map((row, i) => <tr className="border-b" key={i}>{fields.map(f => {
        const cell = row.find(item => fieldId(item) === fieldId(f));
        return <td className="max-w-64 break-words p-2" key={fieldId(f)}><bdi>{cell ? display({ ...f, value: cell.value }, ar) : "—"}</bdi></td>;
      })}</tr>)}</tbody>
    </table>
  </div>;
}

export function Preview({ fields }: { fields: StudioField[] }) {
  const { t, i18n } = useTranslation("workflows");
  const [ar, setAr] = useState(i18n.language.startsWith("ar"));
  const [reader, setReader] = useState(false);
  const [values, setValues] = useState<Values>(new Map());
  const [samples, setSamples] = useState<StudioField[][]>([]);
  return <section className="min-w-0 space-y-3 rounded-lg border bg-muted/20 p-3">
    <h2 className="font-medium">{t("productPreview")} · {t("productSamples")}</h2>
    <div className="flex flex-wrap gap-2">
      <Button type="button" variant="outline" onClick={() => setAr(!ar)}>{ar ? "English" : "العربية"}</Button>
      <Button type="button" variant="outline" onClick={() => setReader(!reader)}>{t(reader ? "productOperator" : "productReader")}</Button>
    </div>
    {!reader && <>
      <Inputs fields={fields} values={values} change={setValues} rows={[]} ar={ar} preview />
      <Button type="button" variant="secondary" onClick={() => { setSamples([bind(fields, values), ...samples.slice(0, 9)]); setValues(new Map()); }}>{t("productSample")}</Button>
    </>}
    <Grid fields={fields} records={samples} ar={ar} />
  </section>;
}
