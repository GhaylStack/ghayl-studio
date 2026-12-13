import { useTranslation } from "react-i18next";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { fieldId, blank, option, type StudioField, type Intake } from "./model";
import { Preview, selectStyle } from "./renderer";

export function Designer({ fields, update, forms, base }: {
  fields: StudioField[]; update: (fields: StudioField[]) => void; forms: Intake[]; base?: Intake;
}) {
  const { t, i18n } = useTranslation("workflows");
  const lang = i18n.language.startsWith("ar") ? "arabic" : "english";
  const change = (index: number, patch: Partial<StudioField>) =>
    update(fields.map((item, j) => j === index ? { ...item, ...patch } : item));
  return <div className="min-w-0 space-y-3 sm:col-span-2">
    <p className="text-sm text-muted-foreground">{t("productNote")}</p>
    {fields.map((field, i) => {
      const old = base?.fields.find(f => fieldId(f) === fieldId(field));
      const controls = fields.slice(0, i).filter(f => f.kind === "choice");
      const dependencies = fields.some(f => f.whenField === fieldId(field));
      const options = field.choices ?? [];
      return <fieldset key={fieldId(field)} className="grid min-w-0 gap-3 rounded-lg border p-3 md:grid-cols-3">
        <legend className="px-2 text-sm font-medium">{i + 1} {old && <bdi>{old[lang]}</bdi>}</legend>
        <label>{t("productEn")}<Input required maxLength={60} dir="ltr" value={field.english}
          onChange={e => change(i, { english: e.target.value })} /></label>
        <label>{t("productAr")}<Input required maxLength={60} dir="rtl" value={field.arabic}
          onChange={e => change(i, { arabic: e.target.value })} /></label>
        <label>{t("productType")}<select className={selectStyle} value={field.kind} disabled={!!old || dependencies}
          onChange={e => change(i, { kind: e.target.value, choices: e.target.value === "choice" ? [option(), option()] : null, relatedCollection: null })}>
          <option value="text">{t("productText")}</option><option value="date">{t("productDate")}</option>
          <option value="choice">{t("productChoice")}</option><option value="reference">{t("productReference")}</option>
        </select></label>
        {options.map((choice, n) => <div key={choice.key} className="grid gap-2 rounded-md bg-muted/40 p-2 sm:grid-cols-2 md:col-span-3">
          {(["english", "arabic"] as const).map(l => <label key={l}>{t("productChoice")} {n + 1} · {t(l === "english" ? "productEn" : "productAr")}
            <Input required maxLength={60} dir={l === "english" ? "ltr" : "rtl"} value={choice[l]}
              onChange={e => change(i, { choices: options.map(c => c === choice ? { ...c, [l]: e.target.value } : c) })} />
          </label>)}
          {options.length > 2 && !old?.choices?.some(c => c.key === choice.key) && !fields.some(f => f.whenValue === choice.key) &&
            <Button type="button" variant="outline" onClick={() => change(i, { choices: options.filter(c => c !== choice) })}>{t("productRemove")}</Button>}
        </div>)}
        {field.kind === "choice" && <Button type="button" variant="outline" disabled={options.length >= 20}
          onClick={() => change(i, { choices: [...options, option()] })}>{t("productOption")}</Button>}
        {field.kind === "reference" && <label>{t("productUnit")}
          <select required disabled={!!old} value={field.relatedCollection ?? ""} className={selectStyle}
            onChange={e => change(i, { relatedCollection: e.target.value })}>
            <option value="">{t("productPick")}</option>
            {forms.map(f => <option key={f.id} value={f.collectionId}>{f.request.subject}</option>)}
          </select>
        </label>}
        {controls.length > 0 && <label>{t("productWhen")}
          <select className={selectStyle} disabled={!!old} value={field.whenValue ?? ""} onChange={e => {
            const parent = controls.find(f => f.choices?.some(c => c.key === e.target.value));
            change(i, { hideFromRegister: !!parent?.hideFromRegister || !!field.hideFromRegister, whenField: parent ? fieldId(parent) : null, whenValue: e.target.value || null });
          }}>
            <option value="">{t("productAlways")}</option>
            {controls.flatMap(f => f.choices?.map(c => <option key={c.key} value={c.key}>{f[lang]} · {c[lang]}</option>))}
          </select>
        </label>}
        <div className="flex flex-wrap items-center gap-3 md:col-span-3">
          <label><input type="checkbox" checked={field.required} disabled={!!base && !old?.required}
            onChange={e => change(i, { required: e.target.checked })} /> {t("productRequired")}</label>
          <label><input type="checkbox" checked={!!field.hideFromRegister}
            disabled={!!old || (dependencies && !field.hideFromRegister) || controls.some(f => fieldId(f) === field.whenField && f.hideFromRegister)}
            onChange={e => change(i, { hideFromRegister: e.target.checked })} /> {t("productHideFromRegister")}</label>
          {i > 0 && <Button type="button" variant="outline" disabled={field.whenField === fieldId(fields[i - 1])}
            onClick={() => { const copy = [...fields]; copy.splice(i - 1, 2, field, fields[i - 1]); update(copy); }}>{t("productEarlier")}</Button>}
          {!old && !dependencies && fields.length > 1 && <Button type="button" variant="outline"
            onClick={() => update(fields.filter(f => f !== field))}>{t("productRemove")}</Button>}
        </div>
      </fieldset>;
    })}
    <Button type="button" disabled={fields.length >= 12} variant="outline"
      onClick={() => update([...fields, { ...blank(), required: !base }])}>{t("productMore")}</Button>
    <Preview fields={fields} />
  </div>;
}
