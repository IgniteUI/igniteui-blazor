# MCP Server Setup

> **Part of the [`igniteui-blazor-figma-to-app`](../SKILL.md) skill.** Read it in Phase 0a when a server is missing.

| Server | Purpose | Verify with |
| --- | --- | --- |
| **Figma** | Artboard structure, screenshots, variables | The tools are listed. Do not spend a call on verification |
| **Ignite UI CLI** (`igniteui-cli`) | Component docs and API reference | `list_components({ framework: "blazor" })` |
| **Ignite UI Theming** (`igniteui-theming`) | Palette, component tokens, chart colors | The tools are listed, with `create_theme` and `create_component_theme` |
| **Playwright** | Browser automation and measurement | `browser_navigate` to `about:blank` |

The tools of a new server appear only after the editor or agent session reloads. After you change the configuration, ask the user to reload, then stop.

## Combined configuration

`.mcp.json` in the project root (Claude Code, VS Code and others):

```json
{
  "mcpServers": {
    "figma": {
      "type": "http",
      "url": "https://mcp.figma.com/mcp"
    },
    "igniteui-cli": {
      "type": "stdio",
      "command": "npx",
      "args": ["-y", "@igniteui/mcp-server"]
    },
    "igniteui-theming": {
      "type": "stdio",
      "command": "npx",
      "args": ["-y", "igniteui-theming", "igniteui-theming-mcp"]
    },
    "playwright": {
      "type": "stdio",
      "command": "npx",
      "args": ["-y", "@playwright/mcp@latest"]
    }
  }
}
```

Cursor uses the same `mcpServers` object in `.cursor/mcp.json`, without `type`. Antigravity uses `.agents/mcp_config.json`, Gemini CLI `.gemini/settings.json`. JetBrains: **Settings → Tools → AI Assistant → MCP Servers**.

## The two Ignite UI servers

`npx -y igniteui-cli ai-config --framework blazor` adds `igniteui-cli` and `igniteui-theming` and copies the Agent Skills. It keeps the existing entries.

Do not pin or require a version of the theming server. If the project already pins one, keep it. The tools gain parameters between versions, so read the input schema of a tool before the call, pass an optional parameter only when the schema has it, and check the result as `theme-generation.md` describes.

Do not call `detect_platform`. In a .NET project without a `package.json` it reports "Not detected" ([igniteui-theming#610](https://github.com/IgniteUI/igniteui-theming/issues/610)). Pass `platform: "blazor"` to every tool that accepts it.

## Figma

Figma has two official HTTP servers. Neither has an npm package or needs a secret in the configuration.

| Server | URL | Authentication | How tools find a node |
| --- | --- | --- | --- |
| **Remote** (preferred) | `https://mcp.figma.com/mcp` | Figma OAuth on first use | `fileKey` and `nodeId` from a link |
| **Desktop** | `http://127.0.0.1:3845/mcp` | None. The Figma desktop app runs with the server enabled (**Dev Mode → MCP server → Enable desktop MCP server**) | The file open in the app: a `nodeId`, or the selection |

Claude Code: `claude mcp add --transport http figma https://mcp.figma.com/mcp`. Some clients have a built-in Figma connector. Use it when its tools are listed.

Guides: [remote](https://developers.figma.com/docs/figma-mcp-server/remote-server-installation/), [desktop](https://developers.figma.com/docs/figma-mcp-server/local-server-installation/), [rate limits](https://developers.figma.com/docs/figma-mcp-server/rate-limits-access/).

### Personal access token

Only the Figma **REST API** needs a token: original images (`asset-extraction.md`, Tier 1) and exact variant properties (`design-provenance.md § Step 1`). The user creates it in Figma (**Settings → Security → Personal access tokens**, read access to file content) and exports it in the agent's shell as `FIGMA_TOKEN`. Never write it into a project file or an MCP configuration.

## Troubleshooting

| Problem | Fix |
| --- | --- |
| Tools are missing after a configuration change | Reload the editor or agent session |
| A Figma tool returns an authorization error | Remote: sign in again. Desktop: open the file and enable the server in Dev Mode |
| Figma quota exceeded | The limit depends on the seat. See `figma-exploration.md` |
| `browser_evaluate` fails with "expected string, received undefined" | Pass the code in `function`, not `script` |
| `ERR_CONNECTION_REFUSED` | The app is not running, or the port is different. See `validation-patterns.md` |
| A selector returns `null` for a visible element | The element is in a shadow root. Use the deep-query helper in `validation-patterns.md` |
