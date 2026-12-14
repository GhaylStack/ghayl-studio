import { useId, useState } from "react";
import { useTranslation } from "react-i18next";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { bind, display, fieldId, type Values, type Intake, type StudioField } from "./model";

export const selectStyle = "block w-full min-w-0 rounded-md border bg-background p-2 text-foreground";
function FieldLabel({ field, ar, index }: { field: StudioField; ar: boolean; index: number }) {
  const { t, i18n } = useTranslation("workflows");
  return (ar ? field.arabic : field.english).trim() ||
    <span lang={i18n.language}>{t("productFieldNumber", { number: index + 1 })}</span>;
}

export function Inputs({ fields, values, change, rows, ar, preview = false }: {
  fields: StudioField[]; values: Values; change: (v: Values) => void; rows: Intake[]; ar: boolean; preview?: boolean;
}) {
  const { t } = useTranslation("workflows");
  return <div lang={ar ? "ar" : "en"} dir={ar ? "rtl" : "ltr"} className="grid min-w-0 gap-3 sm:col-span-2 sm:grid-cols-2">
    {bind(fields, values).map((f, index) => {
      if (!f.shown) return null;
      const id = fieldId(f);
      function update(value: string) {
        const next = new Map(values).set(id, value);
        for (const item of bind(fields, next)) if (!item.shown) next.delete(fieldId(item));
        change(next);
      }
      return <label key={id} className="min-w-0 break-words">
        <FieldLabel field={f} ar={ar} index={index} /> {f.required && "*"}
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

export function Grid({ titleId, fields, records, ar, recorded }: { recorded?: boolean; titleId: string; fields: StudioField[]; records: StudioField[][]; ar: boolean }) {
  return <div className="overflow-x-auto" dir={ar ? "rtl" : "ltr"}>
    <table aria-labelledby={titleId} lang={ar ? "ar" : "en"} className="w-full text-start text-sm">
      <thead className="bg-muted"><tr>{fields.map((f, index) => <th scope="col" className="p-2 text-start" key={fieldId(f)}><FieldLabel field={f} ar={ar} index={index} /></th>)}</tr></thead>
      <tbody>{records.map((row, i) => <tr className="border-b" key={i}>{fields.map(f => {
        const cell = row.find(item => fieldId(item) === fieldId(f));
        const label = ar ? "arabic" : "english";
        return <td className="max-w-64 break-words p-2" key={fieldId(f)}>
          {recorded && cell && cell[label] !== f[label] && <small className="block"><bdi>{cell[label]}</bdi></small>}
          <bdi>{cell ? display(recorded ? cell : { ...f, value: cell.value }, ar) : "—"}</bdi>
        </td>;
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
  const titleId = useId();
  return <form className="min-w-0 sm:col-span-2" onSubmit={event => {
    event.preventDefault();
    if (reader) return;
    setSamples([bind(fields, values), ...samples.slice(0, 9)]);
    setValues(new Map());
  }}>
    <section aria-labelledby={titleId} className="min-w-0 space-y-3 rounded-lg border bg-muted/20 p-3">
      <h2 id={titleId} className="font-medium">{t("productPreview")} · {t("productSamples")}</h2>
      <div className="flex flex-wrap gap-2">
        <Button type="button" variant="outline" lang={ar ? "en" : "ar"} onClick={() => setAr(!ar)}>{ar ? "English" : "العربية"}</Button>
        <Button type="button" variant="outline" onClick={() => setReader(!reader)}>{t(reader ? "productOperator" : "productReader")}</Button>
      </div>
      {!reader && <>
        <Inputs fields={fields} values={values} change={setValues} rows={[]} ar={ar} preview />
        <Button type="submit" variant="secondary">{t("productSample")}</Button>
      </>}
      <p role="status" aria-atomic="true" className="sr-only">
        {t(reader ? "productReader" : "productOperator")} · <span lang={ar ? "ar" : "en"}>{ar ? "العربية" : "English"}</span> · {t("productSampleRows", { number: samples.length })}
      </p>
      <Grid titleId={titleId} fields={reader ? fields.filter(f => !f.hideFromRegister) : fields} records={samples} ar={ar} />
    </section>
  </form>;
}
