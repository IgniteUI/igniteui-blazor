# Playwright Validation Patterns

> **Part of the [`igniteui-blazor-figma-to-app`](../SKILL.md) skill.** Read it in Phase 5, before the first browser tool call.

**Measure. Do not estimate by eye.** A screenshot shows where to look. `browser_evaluate` gives the number that you compare with the Figma value.

`Igb*` components render `igc-*` elements with a shadow root, so `document.querySelector('igc-card .title')` returns `null` for parts that you can see. Use the snippets below. They cross the shadow boundary.

- [Start the app](#start-the-app)
- [Sequence for one artboard](#sequence-for-one-artboard)
- [Snippets](#snippets)
- [Severity](#severity)
- [Fix order](#fix-order)
- [Accessibility](#accessibility)

## Start the app

```bash
dotnet watch --non-interactive --launch-profile http
```

Use the `http` URL from `Properties/launchSettings.json`. Every app from the template uses the same port, so give each app its own when you run two. `dotnet watch` applies most Razor and CSS edits without a restart. With `--non-interactive` it restarts after a "rude edit". Without it, a background process waits for an answer and the pages stop loading.

| Symptom | Cause |
| --- | --- |
| Every stylesheet and script returns 500, and no component renders | The app runs outside the `Development` environment, for example with `--no-launch-profile`. Use the launch profile, or set `ASPNETCORE_ENVIRONMENT=Development` |
| Elements are in the DOM, but empty and 0px high | The components are not registered yet, or never. Run the [readiness check](#1-readiness-check) |
| Components render, but clicks do nothing | Static SSR. The page or `<Routes>` has no `@rendermode` |
| The yellow error bar (`#blazor-error-ui`) is visible | An unhandled exception. Read `browser_console_messages` and the terminal |
| A CSS change has no effect | The stylesheet is linked before the theme (`project-setup.md`), or a `.razor.css` rule needs `::deep` |

## Sequence for one artboard

1. `browser_resize` to the `width` and `height` that Phase 1c recorded.
2. `browser_navigate` to the route, **after** the resize. The page can go to `about:blank` on a resize.
3. Readiness check. If it fails, fix that first.
4. Theme audit.
5. `browser_take_screenshot`. Compare it with the Phase 1c reference, section by section.
6. Surfaces, small parts, controls and chart audits. Compare with the Phase 1 tables.
7. Measure every section that looks different.
8. Hover each chart. The plot must not move, and the axis labels must read as in the design.
9. Classify, fix, navigate again, and repeat from step 3 until only Cosmetic and Accepted items remain.
10. [Fluid audit](#8-fluid-audit) at other widths. Then go back to the artboard width and compare again.
11. `browser_snapshot` for accessibility.

Pass code to `browser_evaluate` in `function`, as a function string.

## Snippets

### 1. Readiness check

Blazor connects or downloads its runtime after the page loads, and the components register after that. Every measurement before that point is wrong. This snippet waits up to 10 seconds, and then for the charts to finish their opening animation:

```js
async () => {
  const igc = () => [...document.querySelectorAll('*')].filter(e => e.localName.startsWith('igc-') && e.localName !== 'igc-component-renderer-container');
  const charts = () => [...document.querySelectorAll('[class^="igb-"]')].filter(e => /chart|gauge|graph|map|sparkline/.test(e.className) && e.querySelector('igc-component-renderer-container'));
  const pending = () => [...new Set(igc().filter(e => !customElements.get(e.localName)).map(e => e.localName))];
  const empty = () => charts().filter(e => !e.querySelector('canvas')).map(e => e.className);
  const end = Date.now() + 10000;
  while (Date.now() < end && (!igc().length || pending().length || empty().length)) await new Promise(r => setTimeout(r, 100));
  await document.fonts.ready;
  await new Promise(r => setTimeout(r, charts().length ? 2500 : 500));
  const error = document.querySelector('#blazor-error-ui');
  return { components: igc().length, unregistered: pending(), chartsWithoutCanvas: empty(), blazorError: !!error && getComputedStyle(error).display !== 'none' };
}
```

`unregistered` must be empty. If the app registers modules explicitly, add the missing `Igb…Module`. `components: 0` on a page that has only charts is correct.

### 2. Theme audit

Replace `<VIEW>` with the selector of the element that has the theme: `body` for a global theme, or the class of the view for a scoped theme (`theme-generation.md § 3a`).

```js
() => {
  const view = document.querySelector('<VIEW>');
  const s = getComputedStyle(view), v = n => s.getPropertyValue(n).trim();
  const button = view.querySelector('igc-button[variant="contained"]')?.shadowRoot?.querySelector('[part~="base"]');
  const provider = view.querySelector('igc-theme-provider') ?? view.closest('igc-theme-provider');
  return {
    theme: v('--ig-theme'), variant: v('--ig-theme-variant'), provider: provider && `${provider.theme} ${provider.variant}`, primary: v('--ig-primary-500'), secondary: v('--ig-secondary-500'),
    surface: v('--ig-surface-base') || v('--ig-surface-500'), button: button && getComputedStyle(button).backgroundColor, buttonText: button && getComputedStyle(button).color,
    font: s.fontFamily, loadedFonts: [...new Set([...document.fonts].filter(f => f.status === 'loaded').map(f => f.family))],
    stylesheets: [...document.querySelectorAll('link[rel=stylesheet]')].map(l => l.getAttribute('href'))
  };
}
```

- `theme` and `variant` match Phase 3b. Empty means that no theme is loaded.
- For a scoped theme, `provider` has the same design system and variant. `null` means that the components in the view use the theme of the app.
- `primary` and `button` are your seeds. If they are not, check the order in `stylesheets`, then the palette check in `theme-generation.md § 3c`.
- `buttonText` is the text color of the design. If not, set the `foreground` token (`theme-generation.md § 3d`).
- The design's font is in `loadedFonts`. If not, every text measurement uses a fallback font.

### 3. Measure an element

Use `>>>` to enter a shadow root, for example `.save-button >>> [part~="base"]`.

```js
() => {
  const q = path => path.split('>>>').map(s => s.trim()).reduce((n, s) => n && (n.shadowRoot || n).querySelector(s), document);
  const el = q('<SELECTOR>');
  if (!el) return 'NOT FOUND';
  const s = getComputedStyle(el), r = el.getBoundingClientRect();
  const keys = ['fontFamily', 'fontSize', 'fontWeight', 'lineHeight', 'letterSpacing', 'textTransform', 'color', 'backgroundColor', 'padding', 'gap', 'borderRadius', 'border', 'boxShadow', 'gridTemplateColumns'];
  return { x: r.x, y: r.y, width: r.width, height: r.height, ...Object.fromEntries(keys.map(k => [k, s[k]])) };
}
```

Measure the host element for size and position. Enter the shadow root only for details such as the fill of a button, and use documented `part` names.

### 4. Surfaces audit

Fill the map from Table B. Run it for **every** row, also when the screenshot looks correct.

```js
() => {
  const surfaces = { 'Summary card': '.summary-card', 'Sidebar': '.sidebar' };
  return Object.fromEntries(Object.entries(surfaces).map(([name, selector]) => {
    const el = document.querySelector(selector);
    if (!el) return [name, 'NOT FOUND'];
    const s = getComputedStyle(el), r = el.getBoundingClientRect();
    const outside = [...el.children].filter(c => { const b = c.getBoundingClientRect(); return b.width && (b.right > r.right + 1 || b.bottom > r.bottom + 1 || b.left < r.left - 1 || b.top < r.top - 1); }).map(c => c.className || c.localName);
    return [name, { background: s.backgroundColor, radius: s.borderRadius, padding: s.padding, border: s.border, shadow: s.boxShadow, x: r.x, y: r.y, width: r.width, height: r.height, outside }];
  }));
}
```

- A surface with a fill in Figma is not `rgba(0, 0, 0, 0)`. A section that floats on the page in Figma is.
- `outside` is empty.

### 5. Controls audit

```js
() => [...document.querySelectorAll('igc-button, igc-icon-button, igc-toggle-button, igc-input, igc-select, igc-combo, igc-checkbox, igc-switch, igc-nav-drawer-item, igc-tab, button, a[href], input')]
  .filter(e => (e.localName === 'igc-tab' || e.checkVisibility()) && !e.closest('#blazor-error-ui, #components-reconnect-modal'))
  .map(e => `${e.localName}: ${(e.getAttribute('aria-label') || e.getAttribute('label') || e.textContent || '').trim().replace(/\s+/g, ' ') || '(unlabeled)'}`)
```

Compare with the Phase 1d inventory. A control that is not in the design is invented: remove it. `(unlabeled)` needs an `aria-label`.

### 6. Chart audit

A chart is a canvas, so its colors are not in the DOM. Put the series colors of the design in `expected`, as `rgb(…)`. The snippet returns the ones that the chart does not paint, and its most frequent opaque colors:

```js
() => [...document.querySelectorAll('[class^="igb-"]')].filter(e => e.querySelector('canvas')).map(chart => {
  const expected = ['rgb(157, 231, 114)', 'rgb(109, 177, 255)'], count = {};
  for (const c of chart.querySelectorAll('canvas')) {
    if (!c.width || !c.height) continue;
    const d = c.getContext('2d').getImageData(0, 0, c.width, c.height).data;
    for (let i = 0; i < d.length; i += 16) if (d[i + 3] === 255) { const k = `rgb(${d[i]}, ${d[i + 1]}, ${d[i + 2]})`; count[k] = (count[k] || 0) + 1; }
  }
  const r = chart.getBoundingClientRect();
  return { chart: chart.className, width: r.width, height: r.height, missing: expected.filter(c => !count[c]), colors: Object.entries(count).sort((a, b) => b[1] - a[1]).slice(0, 8).map(e => e[0]) };
})
```

`missing` is empty for a chart that uses every color. If `colors` shows the default palette, the CSS did not reach the chart (`theme-generation.md § 3e`). A translucent area fill does not count; use the color of its line.

The audit does not read text. Look at a screenshot of the chart, and read every axis label.

### 7. Small parts audit

Chips, badges, avatars and buttons are too small to judge in a full screenshot. This snippet returns the painted box of each one:

```js
() => [...document.querySelectorAll('igc-badge, igc-chip, igc-avatar, igc-button, igc-icon-button')].map(host => {
  const part = host.shadowRoot?.querySelector('[part~="base"]') ?? host;
  const painted = [host, part].map(e => getComputedStyle(e));
  const border = painted.map(s => s.borderTopWidth !== '0px' && s.borderTopStyle !== 'none' && !/^rgba\(.*, 0\)$|\/ 0\)$|^transparent$/.test(s.borderTopColor) ? `${s.borderTopWidth} ${s.borderTopColor}` : null).find(Boolean) ?? 'none';
  const r = host.getBoundingClientRect(), s = painted[1];
  return { control: `${host.localName}: ${(host.textContent || host.getAttribute('aria-label') || '').trim()}`, width: r.width, height: r.height, border, background: s.backgroundColor, color: s.color, radius: s.borderRadius };
})
```

A `border` that the design does not have is **Major**. Also compare the x position of icons and labels in a tile with the design: a grid centers an icon that has no `justify-items: start`.

### 8. Fluid audit

Resize to 1920, 1180, 768, 390 and 320px wide. Navigate, wait for the components, and run:

```js
() => ({
  width: innerWidth,
  scrollWidth: document.documentElement.scrollWidth,
  outside: [...document.querySelectorAll('body *')].filter(e => { const r = e.getBoundingClientRect(); return r.width && r.right > innerWidth + 1; }).slice(0, 10).map(e => e.className || e.localName)
})
```

`scrollWidth` equals `width`, and `outside` is empty, except for content that scrolls inside its own container. Then **look at each screenshot**: wrapped text that is covered, a panel that overlaps the next one, or an empty column does not show in these numbers. Text that is part of an image can only be cropped: report it.

### 9. Pixel comparison

The audits miss an offset of a few pixels. Take a PNG screenshot at the artboard's recorded `width` and `height`, and compare it with the Phase 1c reference. Name each section with its box on the page (`x,y,width,height`), so that you see which one is off:

```bash
node <skill folder>/scripts/compare.mjs .figma-reference/dashboard.png dashboard.png sidebar=0,0,240,1024 chart=264,96,700,320
```

The script needs only Node. It scales a 2× reference down, and counts the pixels where a color channel differs by more than 32. Below 1% is close. Text differs slightly in every browser, and a photo or a chart that has other data raises the number, so look at the section before you change it.

### 10. Nearest palette shade

Replace `<VIEW>` as in the [theme audit](#2-theme-audit), and fill `COLORS` with the colors of the census, for example `{ "text-muted": "#8b8d97", "icon-fill": "rgba(255, 204, 145, 0.16)" }`. Run it after the theme loads. It returns the three nearest palette shades of each color with their ΔE, and the alpha of the color:

```js
() => {
  const COLORS = { /* name: color, from the color census of Phase 1d */ };
  const FAMILIES = ['primary', 'secondary', 'gray', 'info', 'success', 'warn', 'error'];
  const SHADES = ['50', '100', '200', '300', '400', '500', '600', '700', '800', '900'];
  const SURFACES = ['base', 'sunken', 'raised', 'overlay'];
  const probe = document.querySelector('<VIEW>').appendChild(document.createElement('i'));
  const ctx = document.createElement('canvas').getContext('2d', { willReadFrequently: true });
  const pixel = c => { probe.style.color = c; ctx.clearRect(0, 0, 1, 1); ctx.fillStyle = getComputedStyle(probe).color; ctx.fillRect(0, 0, 1, 1); return [...ctx.getImageData(0, 0, 1, 1).data]; };
  const lin = c => (c /= 255) <= 0.04045 ? c / 12.92 : ((c + 0.055) / 1.055) ** 2.4;
  const oklab = c => {
    const [r, g, b] = pixel(`rgb(from ${c} r g b / 1)`).map(lin);
    const l = Math.cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b), m = Math.cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b), s = Math.cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b);
    return [0.2104542553 * l + 0.793617785 * m - 0.0040720468 * s, 1.9779984951 * l - 2.428592205 * m + 0.4505937099 * s, 0.0259040371 * l + 0.7827717662 * m - 0.808675766 * s];
  };
  // Skips shades that the generator clips to pure white or black.
  const clipped = n => /^(0,0,0|255,255,255),/.test(pixel(`var(${n})`).join());
  const names = [...FAMILIES.flatMap(f => SHADES.map(s => `--ig-${f}-${s}`)), ...SURFACES.map(s => `--ig-surface-${s}`)];
  const palette = names.filter(n => !clipped(n)).map(n => [n, oklab(`var(${n})`)]);
  const result = Object.entries(COLORS).map(([name, color]) => {
    const lab = oklab(color), alpha = Math.round(pixel(`rgb(from ${color} calc(alpha * 255) 0 0 / 1)`)[0] / 2.55) / 100;
    const near = palette.map(([n, p]) => [n, +(Math.hypot(lab[0] - p[0], lab[1] - p[1], lab[2] - p[2]) * 100).toFixed(1)]).sort((a, b) => a[1] - b[1]).slice(0, 3);
    return { name, color, alpha, nearest: near.map(([n, d]) => `${n} ${d}`).join(', ') };
  });
  probe.remove();
  return result;
}
```

The skill uses ΔE 2 as the limit. Use the result as `theme-generation.md § 3c` describes.

## Severity

| Severity | Rule | Action |
| --- | --- | --- |
| **Critical** | Missing element, unregistered component, Blazor error, overlap, zero height, wrong design system, sideways scrolling | Fix |
| **Major** | Wrong component or variant; invented control; a color, radius, border, shadow or casing that differs; control height off by more than 4px; chart without the design's colors | Fix |
| **Minor** | Spacing off by more than 4px; font size off by more than 2px | Fix |
| **Cosmetic** | The same color in another notation; a size within those limits | Report |
| **Accepted** | A delta ledger entry that the user approved | Report |

- A visibly different shade is **Major**, not Cosmetic.
- Tokens can fix color, radius, border, casing and height, so these are never Accepted.
- If Phase 5 finds a new structural delta, add it to the ledger and ask. It is Accepted only after the user approves it.

```
ISSUE:    Section surface is transparent
LOCATION: .budget-panel (Table B, "Budget")
FIGMA:    background #222222
RENDERED: rgba(0, 0, 0, 0)
SEVERITY: Major
FIX:      .budget-panel { background: var(--surface-panel); }
```

## Fix order

1. A palette seed or type variable, when every instance is wrong.
2. A component token (`create_component_theme`).
3. A documented `::part(…)`, when no token exists.
4. CSS of slotted content that you own.

Never use the internal class names of a component.

When an element is missing: registration → slot name → parameter name → its doc. A wrong slot name renders nothing and gives no error.

## Accessibility

In the `browser_snapshot` output, check that:

- headings follow a logical order, and the page has one `main` and a labeled navigation landmark
- every button, icon button and field has a name
- images that carry meaning have alternative text
- each chart has a text equivalent near it, or an `aria-label` on its container
