# MCP Server Setup

> **Part of the [`igniteui-blazor-figma-to-app`](../SKILL.md) skill.** Read it in Phase 0a when a server is missing.

The tools of a new server appear only after the editor or agent session reloads. After you change the configuration, ask the user to reload, then stop.

## Ignite UI servers

`npx -y igniteui-cli ai-config --framework blazor` adds `igniteui-cli` and `igniteui-theming`. It keeps the existing entries.

Do not pin or require a version of the theming server. If the project already pins one, keep it. The tools gain parameters between versions, so read the input schema of a tool before the call, pass an optional parameter only when the schema has it, and check the result as `theme-generation.md` describes.

## Figma and Playwright

`ai-config` does not add these two. In `.mcp.json`, next to the entries that it wrote:

```json
{
  "mcpServers": {
    "figma": {
      "type": "http",
      "url": "https://mcp.figma.com/mcp"
    },
    "playwright": {
      "type": "stdio",
      "command": "npx",
      "args": ["-y", "@playwright/mcp@latest"]
    }
  }
}
```

The files of other clients, and how their entries differ, are in the [components skill](../../igniteui-blazor-components/SKILL.md).

### Figma

Figma has two official HTTP servers. Neither has an npm package or needs a secret in the configuration.

| Server | URL | Authentication | How tools find a node |
| --- | --- | --- | --- |
| **Remote** (preferred) | `https://mcp.figma.com/mcp` | Figma OAuth on first use | `fileKey` and `nodeId` from a link |
| **Desktop** | `http://127.0.0.1:3845/mcp` | None. The Figma desktop app runs with the server enabled (**Dev Mode → MCP server → Enable desktop MCP server**) | The file open in the app: a `nodeId`, or the selection |

Claude Code: `claude mcp add --transport http figma https://mcp.figma.com/mcp`. Some clients have a built-in Figma connector. Use it when its tools are listed.

If a Figma tool returns an authorization error, sign in again (remote), or open the file and enable the server in Dev Mode (desktop).

Guides: [remote](https://developers.figma.com/docs/figma-mcp-server/remote-server-installation/), [desktop](https://developers.figma.com/docs/figma-mcp-server/local-server-installation/), [rate limits](https://developers.figma.com/docs/figma-mcp-server/rate-limits-access/).

