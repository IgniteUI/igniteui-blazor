// The I18nManager of igniteui-i18n-core, which every Ignite UI component reads its strings from.
interface I18nManager {
  registerI18n(resources: object, locale: string): void;
}

// English is built into Ignite UI; "npm run build" bundles the others into wwwroot/i18n.
const registeredLanguages = new Set<string>(['en']);
let manager: I18nManager | undefined;
let currentLanguage = 'en';

const registerCurrentLanguage = async (): Promise<void> => {
  const language = currentLanguage;
  if (manager === undefined || registeredLanguages.has(language)) return;
  registeredLanguages.add(language);
  try {
    const url = new URL(`i18n/${language}.js`, document.baseURI).href;
    const module = await import(url);
    manager.registerI18n(module[`ResourceStrings${language.toUpperCase()}`], language);
  } catch (error) {
    registeredLanguages.delete(language);
    throw error;
  }
};

// Ignite UI for Blazor does not export the I18nManager, so take it as the target of its first
// "onResourceChange" event (internal, may break on updates).
const nativeDispatchEvent = EventTarget.prototype.dispatchEvent;
const catchManager = function (this: EventTarget, event: Event): boolean {
  if (event.type === 'onResourceChange' && 'registerI18n' in this) {
    manager = this as unknown as I18nManager;
    if (EventTarget.prototype.dispatchEvent === catchManager) {
      EventTarget.prototype.dispatchEvent = nativeDispatchEvent;
    }
    registerCurrentLanguage().catch((error) => console.error(error));
  }
  return nativeDispatchEvent.call(this, event);
};
EventTarget.prototype.dispatchEvent = catchManager;

/** Switches the language of every Ignite UI component on the page. */
export const setLanguage = async (language: string): Promise<void> => {
  currentLanguage = language;
  try {
    await registerCurrentLanguage();
  } finally {
    // The I18nManager watches this attribute; its event lets catchManager find the manager.
    document.documentElement.setAttribute('lang', language);
  }
};
