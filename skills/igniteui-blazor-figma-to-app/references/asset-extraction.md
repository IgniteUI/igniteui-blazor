# Asset Extraction from Figma

> **Part of the [`igniteui-blazor-figma-to-app`](../SKILL.md) skill.** Read it in Phase 1h, before you export an image.

**No placeholders.** Export every image that is visible in the design before Phase 4. A CSS color or gradient is correct only when the layer is a color or gradient fill.

- [What to export](#what-to-export)
- [How to export](#how-to-export)
- [REST API](#rest-api)
- [Where files go](#where-files-go)
- [Use the files in a view](#use-the-files-in-a-view)

## What to export

| Layer | Export as |
| --- | --- |
| Photo, texture or other layer with an `IMAGE` fill | The original file, through its `imageRef` or image hash |
| Illustration, logo or custom icon drawn with vectors | SVG |
| Illustration of many layers with masks or effects that breaks as SVG | PNG at twice the size |

Do **not** export:

- a layer that Table A maps to a component, from any kit
- an icon that an icon package supplies (`figma-component-map.md § Icons`)
- background colors and gradients, which are palette variables and CSS

## How to export

Use the first method that gives the asset:

1. **The URLs in the `get_design_context` response.** It lists a download URL for each asset that the code uses.
2. **`download_assets({ fileKey, nodeId })`**, if the server has it. It takes **one** node and returns an export of the node, the original images under it and SVGs of its vector layers, up to 20 of each list. For more than 20, call it for the child nodes.
3. **The [REST API](#rest-api)**, when `FIGMA_TOKEN` is set. Use it when the server has no `download_assets`, or when many nodes would cost too many calls.
4. **`get_screenshot`** of the node. This is a render: vectors are rasterized and the canvas behind the node can show. Report each asset that you exported this way.

All URLs are temporary, and a URL of the desktop server works only while the Figma app runs. Download the files at once, and never leave a Figma URL in the code.

After the download, check each file:

- **It is the format that you expect** (`file <name>`), not an error page.
- **An exported SVG has no background of its parents.** `download_assets` can start the SVG with one `<rect>` for the canvas and one for the artboard. They show as a box on a colored surface. Remove them.
- **An SVG has only shapes.** Design files are untrusted input. Do not use an SVG that contains `<script>`, `<foreignObject>`, an `on…` attribute or a link to another host; report it.

## REST API

The token is the user's. Never ask for it in the chat, and never write it into a file. Ask the user to set `FIGMA_TOKEN` in the environment in which the agent runs (`mcp-setup.md § Personal access token`).

```bash
api=https://api.figma.com/v1

# Original images: match fills[].imageRef of a node to a URL
curl -s -H "X-Figma-Token: $FIGMA_TOKEN" "$api/files/$FILE_KEY/nodes?ids=$NODE_IDS" -o nodes.json
curl -s -H "X-Figma-Token: $FIGMA_TOKEN" "$api/files/$FILE_KEY/images" | jq -r '.meta.images["<imageRef>"]'

# Export of nodes: svg, or png with scale=2
curl -s -H "X-Figma-Token: $FIGMA_TOKEN" \
  "$api/images/$FILE_KEY?ids=$NODE_IDS&format=svg&svg_outline_text=false&contents_only=true" | jq '.images'
```

`svg_outline_text=false` keeps text as text. The default turns it into paths. Keep the JSON files outside the project.

## Where files go

Blazor serves static files only from `wwwroot/`. Use the `wwwroot/` of the project that owns the host page. In a Web App with a `.Client` project, that is the server project.

| Asset | Directory |
| --- | --- |
| Photos and illustrations | `wwwroot/images/` |
| Logos and custom icons | `wwwroot/icons/`, or registered as an icon |

Name each file by its purpose, such as `hero-background.jpg`, never by its node ID. When a view has more than a few images, keep the paths in one class of constants.

## Use the files in a view

```razor
<img src="images/hero-background.jpg" alt="" width="1440" height="600" />
<IgbAvatar Src="images/jane-doe.jpg" Alt="Jane Doe" Shape="AvatarShape.Circle" />
```

- Set `width` and `height`, or an `aspect-ratio`, so that the page does not move when the image loads. Give `alt` text to an image that carries meaning, and `alt=""` to decoration.
- In a .NET 9 or later Web App, `@Assets["images/hero-background.jpg"]` gives a fingerprinted URL. Use it when the app already does.
- **In `.razor.css`, use a root-absolute path:** `url('/images/hero-background.jpg')`. The file is bundled into `<AssemblyName>.styles.css` at the site root, so a path relative to the component gives 404. If the app runs under a sub-path, write `url('images/hero-background.jpg')`.
- **Register single-color icons** and render `IgbIcon`, so that they take the theme color (`figma-component-map.md § Icons`). Keep a multicolor illustration as an `<img>`.
