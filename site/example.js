// All illustrations use fixed examples. Never read workspace records or store choices.
(() => {
  const lab = document.querySelector(".lab");
  const ar = document.documentElement.lang === "ar";
  const t = (en, arabic) => ar ? arabic : en;
  const tone = "var(--tone)", bg = "var(--paper)", panel = "var(--panel)";
  const line = "var(--line)", ink = "var(--ink)", sub = "var(--sub)";
  const rect = (x, y, w, h, fill, r = 6, stroke = "none", opacity = 1) =>
    `<rect x="${x}" y="${y}" width="${w}" height="${h}" rx="${r}" fill="${fill}" stroke="${stroke}" opacity="${opacity}"/>`;
  const path = (d, stroke = tone, width = 2, fill = "none", dash = "", opacity = 1) =>
    `<path d="${d}" stroke="${stroke}" stroke-width="${width}" fill="${fill}" stroke-dasharray="${dash}" opacity="${opacity}" stroke-linecap="round" stroke-linejoin="round"/>`;
  const dot = (x, y, r, fill = tone, stroke = "none", opacity = 1) =>
    `<circle cx="${x}" cy="${y}" r="${r}" fill="${fill}" stroke="${stroke}" opacity="${opacity}"/>`;
  const label = (x, y, value, cls = "") =>
    `<text x="${x}" y="${y}" class="${cls}" text-anchor="middle" direction="${/[\u0600-\u06ff]/.test(value) ? "rtl" : "ltr"}">${value}</text>`;
  const scenarios = [t("Good","سليم"),t("Damaged","متضرّر"),t("Unassigned","بلا اختيار")];
  function illustrate(i) {
    function field(x,y,name,value,active=false) {
      return label(x+84,y,name,active?"bright":"muted") +
        rect(x,y+14,168,42,panel,7,active?tone:line) + label(x+84,y+41,value);
    }
    const condition = i===1;
    const connector = path("M211 206H260V131H311",condition?tone:sub,2,"none",condition?"":"4 7") +
      path("M260 194l12 12 -12 12 -12-12Z",tone,2,panel);
    return [field(43,44,t("Asset code","رمز الأصل"),"00017") +
      field(43,170,t("Condition","الحالة"),scenarios[i],true) + connector +
      (condition ? field(311,95,t("Optional note","ملاحظة اختيارية"),t("Cracked case","شق في الغلاف"),true) :
        rect(311,108,168,44,panel,9,line)+label(395,135,t("Note hidden","الملاحظة مخفية"),"muted")) +
      label(395,194,t("Form preview","معاينة النموذج"),"muted"),
      condition ? t("Note visible.","تظهر الملاحظة.") : t("Note hidden.","تُخفى الملاحظة."),
      t("The optional note depends on an earlier choice. Select Damaged to reveal it.",
        "يعتمد ظهور الملاحظة الاختيارية على حقل اختيار سابق. اختر «متضرّر» لإظهارها.")];
  }
  const choices = lab.querySelector(".switch");
  const view = lab.querySelector(".lab-view");
  const result = lab.querySelector(".readout");
  const buttons = scenarios.map((name, index) => {
    const b = document.createElement("button");
    b.type = "button";
    b.textContent = name;
    b.addEventListener("click", () => select(index));
    choices.append(b);
    return b;
  });
  function select(index) {
    const [drawing, title, detail] = illustrate(index);
    view.innerHTML = `<svg class="play" aria-hidden="true" viewBox="0 0 540 286">${drawing}</svg>`;
    const lead = document.createElement("strong");
    lead.textContent = scenarios[index] + " · " + title + " ";
    result.replaceChildren(lead, detail);
    buttons.forEach((button, i) => button.setAttribute("aria-pressed", String(index === i)));
  }
  select(1);
  lab.hidden = false;
})();
