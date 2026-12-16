// The I18nManager of igniteui-i18n-core, which every Ignite UI component reads its strings from.
interface I18nManager {
  registerI18n(resources: object, locale: string): void;
}

let manager: I18nManager | undefined;
let currentLanguage = 'en';

// One registration per language, shared by every call that selects it while it is loading.
const registrations = new Map<string, Promise<void>>();

// English is built into Ignite UI; "npm run build" bundles the others into wwwroot/i18n.
const register = (language: string): Promise<void> => {
  const target = manager;
  if (target === undefined || language === 'en') return Promise.resolve();
  let registration = registrations.get(language);
  if (registration === undefined) {
    const url = new URL(`i18n/${language}.js`, document.baseURI).href;
    registration = import(url)
      .then((module) => target.registerI18n(module[`ResourceStrings${language.toUpperCase()}`], language))
      .catch((error) => {
        registrations.delete(language);
        throw error;
      });
    registrations.set(language, registration);
  }
  return registration;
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
    register(currentLanguage).catch((error) => console.error(error));
  }
  return nativeDispatchEvent.call(this, event);
};
EventTarget.prototype.dispatchEvent = catchManager;

/** Switches the language of every Ignite UI component on the page. */
export const setLanguage = async (language: string): Promise<void> => {
  currentLanguage = language;
  try {
    await register(language);
  } finally {
    // A later call may have changed the selection while this one waited for its strings.
    // The I18nManager watches this attribute; its event lets catchManager find the manager.
    if (currentLanguage === language) document.documentElement.setAttribute('lang', language);
  }
};
