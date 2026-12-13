import type { RequestRow } from "@/api/workflows";

export type Option = { english: string; arabic: string; key: string };
export type StudioField = {
  english: string; arabic: string; kind: string; value: string | null;
  key: string | null; required: boolean; choices?: Option[] | null;
  hideFromRegister?: boolean;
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

export const option = () => ({ key: crypto.randomUUID(), english: "", arabic: "" });
export const blank = (): StudioField => ({ ...option(), required: true, kind: "text", value: null });
