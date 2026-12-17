---
license: MIT
name: igniteui-blazor-grids
description: "Covers all Ignite UI for Blazor data grids (Grid Lite, Flat Grid, Tree Grid, Hierarchical Grid, Pivot Grid): setup, columns and templates, sorting, filtering, selection, cell and row editing, grouping, summaries, toolbar, Excel/CSV/PDF export, paging, remote and server-side data, virtualization, sizing, state persistence, and migrating Grid Lite to IgbGrid. WHEN TO USE: grids, tables, tabular data, cell editing, row selection, column pinning or hiding, grouped rows, pivot tables, tree or hierarchical data, master-detail views, grid export, or choosing a grid type. WHEN NOT TO USE: non-grid components such as lists, the tree view, or charts (use igniteui-blazor-components), grid colors, themes, or design tokens (use igniteui-blazor-theming), or building a whole view from a design image (use igniteui-blazor-generate-from-image-design) or a Figma file (use igniteui-blazor-figma-to-app)."
user-invocable: true
---

# Ignite UI for Blazor - Data Grids

## How to use this skill

1. Pick the grid type from the [decision guide](#choosing-a-grid-type).
2. Read **every** reference file matching the request (in one parallel batch) — a request often spans several, e.g. remote paging plus editing needs `paging-remote.md` **and** `editing.md`.
3. If the `igniteui-cli` MCP server is available, call `get_doc(framework: "blazor", name: "<slug>")` for the grid and each feature, and `search_api` / `get_api_reference` for exact signatures. MCP output wins over this skill on any conflict.
4. Write code from what you read. Grid APIs differ sharply between Ignite UI's Angular, React, and Blazor products — do not carry syntax over from another framework, and say so plainly when something is not covered rather than guessing.

**Without the MCP server this skill still works** — the reference files are self-contained. Do not configure MCP unprompted; if the user wants it, see [MCP server (optional)](#mcp-server-optional).

### Routing table

| Task | Read |
|---|---|
| Quick start, columns, data types, cell/header/editor templates, column groups, multi-row layout, pinning, sorting UI, filtering UI, selection | [`references/structure.md`](./references/structure.md) |
| Grouping, summaries, cell merging, toolbar, Excel/CSV/PDF export, virtualization, row drag, action strip, master-detail, clipboard | [`references/features.md`](./references/features.md) |
| Grid Lite, Tree Grid, Hierarchical Grid, Pivot Grid specifics | [`references/types.md`](./references/types.md) |
| Programmatic sort / filter / group, `@ref` access, custom strategies | [`references/data-operations.md`](./references/data-operations.md) |
| Cell editing, row editing, validation, custom editors, add/delete rows | [`references/editing.md`](./references/editing.md) |
| Paging, remote data, server-side operations, virtual scrolling | [`references/paging-remote.md`](./references/paging-remote.md) |
| State persistence (`IgbGridState`, save/restore) | [`references/state.md`](./references/state.md) |
| Grid width/height, column sizing, row height, density | [`references/sizing.md`](./references/sizing.md) |
| Performance, live/real-time data, JavaScript cell templates (`BodyTemplateScript`) | [`references/features.md`](./references/features.md#virtualization--performance), [`references/structure.md`](./references/structure.md#javascript-cell-templates-bodytemplatescript), [`references/sizing.md`](./references/sizing.md#live-data-give-the-grid-element-a-pixel-height) |
| Migrating `IgbGridLite` → `IgbGrid` | [`references/grid-migration.md`](./references/grid-migration.md) |

## Choosing a grid type

Ask in order:

1. **Read-only display** with sorting, filtering, and virtualization but no editing, selection, or paging → **`IgbGridLite`** (MIT, separate package).
2. **Pivot analytics** — rows/columns/values users can drag to reshape → **`IgbPivotGrid`**.
3. **Parent-child where each level has a different schema** (Companies → Departments → Employees) → **`IgbHierarchicalGrid`**.
4. **Parent-child within one schema** (`ManagerId` self-reference, or a nested children array) → **`IgbTreeGrid`**.
5. **Flat table needing enterprise features** (editing, grouping, paging, export) → **`IgbGrid`**.

When Grid Lite's capabilities run out, the upgrade path is always `IgbGrid` — never a non-grid component. See [`grid-migration.md`](./references/grid-migration.md).

| Grid | Module | Package |
|---|---|---|
| `IgbGridLite` | No module registry required | `IgniteUI.Blazor.GridLite` (MIT) |
| `IgbGrid` | `IgbGridModule` | `IgniteUI.Blazor` / `.Trial` |
| `IgbTreeGrid` | `IgbTreeGridModule` | `IgniteUI.Blazor` / `.Trial` |
| `IgbHierarchicalGrid` | `IgbHierarchicalGridModule` | `IgniteUI.Blazor` / `.Trial` |
| `IgbPivotGrid` | `IgbPivotGridModule` | `IgniteUI.Blazor` / `.Trial` |

Grids are **not** included in `IgniteUI.Blazor.Lite`. From 26.2, `IgniteUI.Blazor` / `.Trial` depends on `IgniteUI.Blazor.Lite` and brings it in, so the app needs no Lite reference. A direct Lite reference must not be older than the full package's, or restore fails with `NU1605`. Before 26.2 they cannot be referenced together (`RZ9985: Multiple components use the tag …`, `CS0121` on `AddIgniteUIBlazor`).

## Prerequisites

| Requirement | Value |
|---|---|
| .NET SDK | 8.0 or later |
| Registration | `builder.Services.AddIgniteUIBlazor(typeof(IgbGridModule), …)` in `Program.cs` |
| Using directive | `@using IgniteUI.Blazor.Controls` in `_Imports.razor` |
| CSS — full grids | **both** `_content/IgniteUI.Blazor/themes/light/bootstrap.css` **and** `_content/IgniteUI.Blazor/themes/grid/light/bootstrap.css` |
| CSS — Grid Lite | `_content/IgniteUI.Blazor.GridLite/themes/light/bootstrap.css` only — not the two above |
| Script | None (JS initializer). Only full grids on `IgniteUI.Blazor`/`.Trial` 26.1.x and earlier need `_content/IgniteUI.Blazor/app.bundle.js` before the Blazor framework script in Blazor Web Apps, as a plain `src` (not `@Assets[...]`) |

The grid-specific stylesheet is easy to miss and is required whenever any full-featured grid is on the page. Full setup detail lives in the components skill's [`setup.md`](../igniteui-blazor-components/references/setup.md).

## Feature availability

| Feature | GridLite | Grid | TreeGrid | HierarchicalGrid | PivotGrid |
|---|---|---|---|---|---|
| Sorting | ✅ | ✅ | ✅ | ✅ | dimension-based |
| Filtering | ✅ | ✅ | ✅ | ✅ | dimension-based |
| Column hiding / resizing | ✅ | ✅ | ✅ | ✅ | ❌ |
| Row / cell / column selection | ❌ | ✅ | ✅ (cascade) | ✅ | ❌ |
| Cell / row editing, row adding | ❌ | ✅ | ✅ | ✅ | ❌ |
| Grouping | ❌ | ✅ **only** | ❌ | ❌ | use dimensions |
| Summaries | ❌ | ✅ | ✅ | ✅ | built-in aggregations |
| Paging | ❌ | ✅ | ✅ | ✅ | ❌ |
| Column pinning / moving | ❌ | ✅ | ✅ | ✅ | ❌ |
| Multi-column headers | ❌ | ✅ | ✅ | ✅ | ❌ |
| Row dragging | ❌ | ✅ | ✅ | ✅ | ❌ |
| Master-detail | ❌ | ✅ **only** | ❌ | use `IgbRowIsland` | ❌ |
| Toolbar, Excel/CSV export | ❌ | ✅ | ✅ | ✅ | ❌ |
| Cell merging | ❌ | ✅ **only** | ❌ | ❌ | ❌ |
| State persistence | ❌ | ✅ | ✅ | ✅ | ✅ |
| Virtualization | ✅ | ✅ | ✅ | ✅ | ✅ |
| Load on demand | ❌ | ❌ | ✅ via `LoadChildrenOnDemandScript` | ✅ via `GridCreatedScript` | ❌ |
| Remote data ops | `DataPipelineConfiguration` | events (see `paging-remote.md`) | events | events | ❌ |

**Batch editing is not available in Blazor** on any grid type. Supported editing modes are cell editing and row editing only — never generate batch-editing code.

## Grid-wide rules

- **Set `PrimaryKey`.** Selection, editing, row-targeted APIs, and state persistence all depend on it.
- **Set `Height`**, as a CSS length or as `100%` of a parent with a definite height. Unset, the grid is about 10 rows tall whatever its container ([`sizing.md`](./references/sizing.md)).
- **Prefer `AutoGenerate="false"`** so column order, types, and templates are explicit.
- **Set `DataType` on every column** — it drives the filter conditions, sort comparison, editor, and formatting.
- **`Data` must be a materialized collection** (`List<T>`, `T[]`), not `IQueryable` or JSON.
- **Use `@ref` for programmatic access**, and only after first render — the reference is `null` in `OnInitialized`.
- **Do not set column `Width` unless asked.** Without widths the grid distributes space proportionally and fills the container; fixed widths usually leave a gap on the right.
- Docs slugs follow `components/grid-lite/{topic}` and `components/grids/{grid|treegrid|hierarchicalgrid|pivotgrid}/{topic}`.

## MCP server (optional)

`@igniteui/mcp-server` provides `list_components`, `get_doc`, `search_docs`, `search_api`, `get_api_reference`, all taking `framework: "blazor"`. To enable it, add to `.mcp.json` in the workspace root:

```json
{
  "mcpServers": {
    "igniteui-cli": {
      "type": "stdio",
      "command": "npx",
      "args": ["-y", "@igniteui/mcp-server"]
    }
  }
}
```

Or `.cursor/mcp.json` / `.agents/mcp_config.json` (Antigravity) / `.gemini/settings.json` (Gemini CLI) / `claude_desktop_config.json` (key `mcpServers`, no `type` needed):

```json
{ "mcpServers": { "igniteui-cli": { "command": "npx", "args": ["-y", "@igniteui/mcp-server"] } } }
```

Reload the editor afterwards. JetBrains: **Settings → Tools → AI Assistant → MCP Servers**, command `npx`, arguments `@igniteui/mcp-server`.

## Related skills

- [`igniteui-blazor-components`](../igniteui-blazor-components/SKILL.md) — every non-grid component, plus charts
- [`igniteui-blazor-theming`](../igniteui-blazor-theming/SKILL.md) — themes, palettes, design tokens
