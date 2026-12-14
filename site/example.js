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
  const repeat = (n, draw) => Array.from({ length: n }, (_, i) => draw(i)).join("");
  const layer = (name, content, delay = 0) =>
    `<g class="${name}" style="--wait:${delay}ms">${content}</g>`;
  const number = n => n.toLocaleString(ar ? "ar-OM" : "en", {useGrouping:false});
  const reduce = matchMedia("(prefers-reduced-motion: reduce)");

  const scenarios = [t("Good","سليم"),t("Damaged","متضرّر"),t("Unassigned","بلا اختيار")];
  const control = {name:t("Preview as a register reader","المعاينة بصفة قارئ للسجل")};
  function illustrate(i, reader) {
    const field=(x,y,name,value,active=false) =>
      label(x+84,y,name,active?"bright":"muted")+
      rect(x,y+14,168,42,panel,7,active?tone:line)+label(x+84,y+41,value);
    const visible=i===1 && !reader;
    const connector = layer(visible?"draw":"", path("M211 206H260V131H311",visible?tone:sub,2,"none",visible?"":"4 7"),90) +
      path("M260 194l12 12 -12 12 -12-12Z",tone,2,panel);
    const note=visible?field(311,95,t("Optional note","ملاحظة اختيارية"),t("Cracked case","شق في الغلاف"),true):
      rect(311,108,168,44,panel,9,line)+label(395,135,t("Note hidden","الملاحظة مخفية"),"muted");
    return [field(43,44,t("Asset code","رمز الأصل"),"00017")+
      layer("appear",field(43,170,t("Condition","الحالة"),scenarios[i],true))+
      connector+layer("appear",note,visible?440:130)+
      label(395,194,reader?t("Shared register","السجل المشترك"):t("Form preview","معاينة النموذج"),"muted"),
      visible?t("Note visible.","تظهر الملاحظة."):t("Note hidden.","تُخفى الملاحظة."),
      reader?t("The builder hid this field from the shared register, even for damaged items.",
        "أخفى المصمّم هذا الحقل عن قرّاء السجل حتى للأصول المتضرّرة."):
        t("Only Damaged reveals the optional note on the form. Try the reader view.",
          "يظهر حقل الملاحظة الاختيارية عند اختيار «متضرّر» فقط. جرّب معاينة القارئ.")];
  }

  const choices = lab.querySelector(".switch");
  const view = lab.querySelector(".lab-view");
  const result = lab.querySelector(".readout");
  const controls = document.createElement("div");
  controls.className = "lab-controls";
  const caption = document.createElement("label");
  const input = document.createElement("input");
  const measure = document.createElement("bdi");
  measure.className = "setting";
  input.type = control.steps ? "range" : "checkbox";
  input.id = "lab-input";
  if (control.steps) {
    [input.min, input.max, input.step] = control.steps;
    input.value = control.initial;
  }
  caption.textContent = control.name;
  caption.htmlFor = input.id;
  const reset = document.createElement("button");
  reset.type = "button";
  reset.className = "restart";
  reset.title = t("Reset example", "إعادة ضبط المثال");
  reset.setAttribute("aria-label", reset.title);
  reset.innerHTML = '<svg aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-linecap="round" stroke-width="2"><path d="M4 11a8 8 0 1 1 2 7M4 4v7h7"/></svg>';
  if (control.steps) controls.append(caption, input, measure, reset);
  else controls.append(input, caption, reset);
  choices.after(controls);

  const buttons = scenarios.map((name, index) => {
    const b = document.createElement("button");
    b.type = "button";
    b.textContent = name;
    b.addEventListener("click", () => select(index));
    b.addEventListener("keydown", event => {
      const forward = ar ? "ArrowLeft" : "ArrowRight";
      const backward = ar ? "ArrowRight" : "ArrowLeft";
      const key = event.key;
      if (![forward, backward, "Home", "End"].includes(key)) return;
      event.preventDefault();
      const next = key === "Home" ? 0 : key === "End" ? scenarios.length - 1 :
        (index + (key === forward ? 1 : -1) + scenarios.length) % scenarios.length;
      buttons[next].focus();
      select(next);
    });
    choices.append(b);
    return b;
  });

  let current = 1;
  function select(index, scrubbing = false) {
    current = index;
    const value = control.steps ? input.valueAsNumber : input.checked;
    if (control.steps) {
      const amount = control.describe(value);
      measure.textContent = amount;
      input.setAttribute("aria-valuetext", amount);
      input.style.setProperty("--fill", (value-input.min)/(input.max-input.min)*100+"%");
    }
    const [drawing, title, detail] = illustrate(index, value);
    const motion = !reduce.matches && !scrubbing;
    view.innerHTML = `<svg class="${motion ? "story" : ""}" aria-hidden="true" viewBox="0 0 540 286">${drawing}</svg>`;
    if (motion) {
      for (const stroke of view.querySelectorAll(".draw path")) stroke.setAttribute("pathLength", "1");
    }
    const lead = document.createElement("strong");
    lead.textContent = scenarios[index] + " · " + title + " ";
    result.replaceChildren(lead, detail);
    buttons.forEach((button, i) => button.setAttribute("aria-pressed", String(index === i)));
  }
  reset.addEventListener("click", () => {
    if (control.steps) input.value = control.initial;
    else input.checked = false;
    select(1);
  });
  input.addEventListener("input", () => select(current, !!control.steps));
  select(1);
  lab.hidden = false;
  const demo = document.querySelector("[data-demo]");
  demo.href = "#example";
  demo.addEventListener("click", event => {
    if (event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;
    requestAnimationFrame(() => buttons[current].focus({preventScroll:true}));
  });
})();
