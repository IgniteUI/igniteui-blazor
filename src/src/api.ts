/**
 * Public JS API of Ignite UI for Blazor, served at `_content/IgniteUI.Blazor/api.js`.
 *
 * The interop bundle imports this module too, so the registry below is a single instance.
 */
import { configureTheme as igcConfigureTheme } from 'igniteui-webcomponents/theming/config.js';
import { html as litHtml } from 'lit-html';

// Explicit tag type keeps api.d.ts standalone (no lit-html type dependency for consumers).
export type TemplateTag = (strings: TemplateStringsArray, ...values: unknown[]) => unknown;

/** lit-html's template tag — use to build client html templates with */
export const html: TemplateTag = litHtml;

// The theme types mirror igniteui-webcomponents', declared here to keep api.d.ts standalone.

/** Design system whose styles the components use. */
export type Theme = 'material' | 'bootstrap' | 'indigo' | 'fluent';

/** Color scheme of a theme. */
export type ThemeVariant = 'light' | 'dark';

/**
 * Sets the theme and variant whose structural styles every component on the page uses by calling
 * `configureTheme` from `igniteui-webcomponents`. It does not swap the theme stylesheet, which holds the palette.
 * Components inside a theme provider follow the provider instead.
 * @param variant - Defaults to `'light'`.
 */
export const configureTheme: (theme: Theme, variant?: ThemeVariant) => void = igcConfigureTheme;

// The icon types and signatures below mirror igniteui-webcomponents', declared here to keep api.d.ts standalone; only
// every function returns a Promise here (see below). The functions call igniteui-webcomponents' own: the icon registry
// is global (a single instance on globalThis, even across bundles).

/** Identifies a registered icon by its name and the collection it belongs to. */
export interface IconMeta {
  /** The name identifier of the icon in the collection. */
  name: string;
  /** The name of the collection the icon is registered in. */
  collection: string;
}

/** Options for registering an SVG icon. */
export interface RegisterIconOptions {
  /** The collection to register the icon in. Defaults to `'default'`. */
  collection?: string;
  /**
   * Whether to strip SVG meta elements (`<title>` and `<desc>`) from the icon before storing it.
   * This prevents the native browser tooltip on hover; the title text stays available as the
   * `aria-label` of the host icon element. Defaults to `false`.
   */
  stripMeta?: boolean;
}

export interface RegisterIcon {
  /**
   * Registers an icon by fetching it from a URL.
   * @param collection - The collection to register the icon in (default: `'default'`)
   */
  (name: string, url: string, collection?: string): Promise<void>;
  /**
   * Registers an icon by fetching it from a URL.
   * @param options - Registration options: target collection and/or `stripMeta`
   */
  (name: string, url: string, options?: RegisterIconOptions): Promise<void>;
}

export interface RegisterIconFromText {
  /**
   * Registers an icon from SVG text content.
   * @param collection - The collection to register the icon in (default: `'default'`)
   */
  (name: string, iconText: string, collection?: string): Promise<void>;
  /**
   * Registers an icon from SVG text content.
   * @param options - Registration options: target collection and/or `stripMeta`
   */
  (name: string, iconText: string, options?: RegisterIconOptions): Promise<void>;
}

// The registry (and the part of lit it reaches) loads on the first icon call, not with this module: the initializer
// imports this module before Blazor starts, and an app may register no icons. The calls chain on the one import, so
// they apply in call order even when not awaited. A failed import is retried by the next call.
type IconRegistry = typeof import('igniteui-webcomponents/components/icon/icon.registry.js');
let iconRegistry: Promise<IconRegistry> | undefined;
const loadIconRegistry = () =>
  (iconRegistry ??= import('igniteui-webcomponents/components/icon/icon.registry.js').catch((e) => {
    iconRegistry = undefined;
    throw e;
  }));

/** Registers an icon by fetching it from a URL, for every icon on the page. Resolves once the icon is registered. */
export const registerIcon: RegisterIcon = async (
  name: string,
  url: string,
  collectionOrOptions?: string | RegisterIconOptions,
) => (await loadIconRegistry()).registerIcon(name, url, collectionOrOptions);

/**
 * Registers an icon from SVG text content, for every icon on the page. Resolves once the icon is registered
 * (the registry loads on the first icon call).
 */
export const registerIconFromText: RegisterIconFromText = async (
  name: string,
  iconText: string,
  collectionOrOptions?: string | RegisterIconOptions,
) => (await loadIconRegistry()).registerIconFromText(name, iconText, collectionOrOptions);

/**
 * Sets an icon reference (an alias) that points to another icon, for every icon on the page. Resolves once the
 * reference is set (the registry loads on the first icon call).
 */
export const setIconRef = async (name: string, collection: string, icon: IconMeta): Promise<void> =>
  (await loadIconRegistry()).setIconRef(name, collection, icon);

/** Registry record; only the bundle uses it. @internal */
export interface RegisteredScript {
  /** `true` = the function is a factory invoked for the value; `false` = the function *is* the value. */
  readonly shouldCall: boolean;
  readonly func: Function;
}

/** Registry shared on `globalThis` by every Ignite UI for Blazor product's `api.js`. Data only, no methods; a shape change needs a new key version. */
interface ScriptStore {
  readonly scripts: Map<string, RegisteredScript>;
  readonly events: EventTarget;
}
const store = ((globalThis as unknown as Record<symbol, ScriptStore | undefined>)[
  Symbol.for('igniteui.blazor.scripts.v1')
] ??= { scripts: new Map(), events: new EventTarget() });
const scripts = store.scripts;
/** Dispatches `registered` (detail: the script name) after each `registerScript` call. Underscore-prefixed like every export the bundle uses but the typings hide. @internal */
export const _scriptRegistryEvents = store.events;

/**
 * Registers a script usable from a `*Script` component parameter.
 *
 * The function is the script. With `shouldCall`, the function is instead called
 * when the component parameter is resolved and its return value is the script.
 */
export function registerScript(name: string, func: Function, shouldCall = false): void {
  scripts.set(name, { shouldCall, func });
  _scriptRegistryEvents.dispatchEvent(new CustomEvent('registered', { detail: name }));
}

/** Removes a previously registered script. */
export function removeScript(name: string): void {
  scripts.delete(name);
}

/** Gets a previously registered script, if any. @internal */
export function _getRegisteredScript(name: string): RegisteredScript | undefined {
  return scripts.get(name);
}
