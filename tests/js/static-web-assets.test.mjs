import assert from 'node:assert/strict';
import { existsSync, readdirSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { test } from 'node:test';

const wwwroot = 'src/wwwroot';
const read = (name) => readFileSync(join(wwwroot, name), 'utf8');
const jsFiles = readdirSync(wwwroot).filter((f) => f.endsWith('.js'));
const exportsOf = (source) =>
  [...source.matchAll(/export\s*\{([^}]*)\}/g)]
    .flatMap((m) => m[1].split(','))
    .map((e) =>
      e
        .trim()
        .split(/\s+as\s+/)
        .pop(),
    )
    .sort();

test('no emitted file inspects its own URL', () => {
  for (const f of jsFiles) {
    assert.doesNotMatch(read(f), /document\.currentScript|import\.meta/, f);
  }
});

test('initializer is a flat import list covering the app entry, api.js and interop.js', () => {
  const lines = read('IgniteUI.Blazor.Lite.lib.module.js').trim().split('\n');
  const imported = lines.map((l) => {
    const m = /^import '\.\/(.+)';$/.exec(l);
    assert.ok(m, `unexpected initializer line: ${l}`);
    assert.ok(jsFiles.includes(m[1]), `initializer imports a missing file: ${m[1]}`);
    return m[1];
  });
  assert.ok(
    imported.some((f) => /^app\..+\.bundle\.js$/.test(f)),
    'app entry missing',
  );
  assert.ok(imported.includes('api.js'), 'api.js missing');
  assert.ok(imported.includes('interop.js'), 'interop.js missing');
  // api.js re-exports configureTheme: the components it shares a package with must still load lazily.
  assert.ok(!imported.some((f) => f.startsWith('igniteui-webcomponents.')), 'the components bundle is loaded eagerly');
  // api.js loads the icon registry on the first icon call, not before Blazor starts.
  const lazy = [...read('api.js').matchAll(/import\(\s*[`'"]\.\/([^`'"]+)[`'"]\s*\)/g)].map((m) => m[1]);
  assert.ok(lazy.length > 0, 'api.js imports no lazy chunk: the icon registry is bundled into it');
  for (const f of lazy) {
    assert.ok(!imported.includes(f), `the initializer loads ${f}, which api.js loads lazily`);
  }
});

test('api.js exports exactly what api.d.ts declares, plus the internals the bundle uses', () => {
  // api.d.ts is generated separately. With preserveEntrySignatures 'allow-extension' rolldown may add exports to api.js
  // (shared modules it hoists into the entry, e.g. after an igniteui-webcomponents upgrade); an exact match catches that.
  const dts = read('api.d.ts');
  const declared = [...dts.matchAll(/^export declare (?:function|const|let) (\w+)/gm)].map((m) => m[1]);
  assert.ok(declared.length > 0, 'api.d.ts declares no runtime exports');
  assert.doesNotMatch(dts, /@internal/, 'stripInternal did not run');
  // @internal exports: used by the bundle, hidden from the typings.
  const internal = ['_getRegisteredScript', '_scriptRegistryEvents'];
  assert.deepEqual(exportsOf(read('api.js')), [...declared, ...internal].sort());
});

test('lit-html.js is the real lit-html module', async () => {
  // A strict entry signature is what makes it swappable for another lit-html copy via import map.
  const real = Object.keys(await import('lit-html')).sort();
  assert.deepEqual(exportsOf(read('lit-html.js')), real);
  // ...and it must be the implementation, not a facade re-exporting a copy that landed in another chunk
  // (which chunk groups can cause), or the override would leave the library on its own copy.
  assert.deepEqual(
    jsFiles.filter((f) => read(f).includes('litHtmlVersions')),
    ['lit-html.js'],
  );
});

test('no Ignite UI window state', () => {
  const windowState = /\b__ig[A-Z]/;
  assert.match('w.__igLoaded = 1', windowState);
  for (const f of jsFiles) {
    assert.doesNotMatch(read(f), windowState, f);
  }
});

test('interop.js exports the client interop the components import', () => {
  // The .NET side imports this module by path and calls these names (BaseRendererControl, RuntimeHelper, IgniteUIBlazor).
  assert.deepEqual(exportsOf(read('interop.js')), [
    'checkReady',
    'requestLoad',
    'sendMessage',
    'setResourceString',
    'unmarshalledDataSourceClear',
    'unmarshalledDataSourceCreate',
    'unmarshalledDataSourceCreateDataIntents',
    'unmarshalledDataSourceInsert',
    'unmarshalledDataSourceRemove',
    'unmarshalledDataSourceUpdate',
    'waitForLoaded',
  ]);
});

test('no interop functions on window', () => {
  // The interop is reached through interop.js (JS isolation); a second Ignite UI package brings its own module.
  const interopGlobal =
    /\big(?:SendMessages?|CheckReady|WaitForLoaded|RequestLoad|SetResourceString|ConvertReturnValue|UnmarshalledDataSource\w*)\b|\braisingEvent\b/;
  assert.match('window.igSendMessage = f', interopGlobal);
  assert.doesNotMatch('window.igRegisterScript = f', interopGlobal);
  for (const f of jsFiles) {
    assert.doesNotMatch(read(f), interopGlobal, f);
  }
});

test('legacy script globals and compatibility bundle are not emitted', () => {
  assert.equal(existsSync(join(wwwroot, 'app.bundle.js')), false);
  const emitted = jsFiles.map(read).join('\n');
  assert.doesNotMatch(emitted, /igRegisterScript|igRemoveScript|igTemplating/);
});

test('no free `global` references (webpack polyfilled it; ESM does not)', () => {
  const nodeGlobal = /[^\w$.]global\./;
  assert.match('x=global.getValue', nodeGlobal); // the pattern is live
  for (const f of jsFiles) {
    assert.doesNotMatch(read(f), nodeGlobal, f);
  }
});

test('legal notices survive: in-source ones inline, dependencies via the license manifest', () => {
  assert.ok(existsSync('src/THIRD-PARTY-LICENSES.md'), 'build.license manifest missing next to the csproj');
  // Notices inside our own sources (e.g. vendored snippets) are invisible to build.license, so they must stay inline.
  const emitted = jsFiles.map(read).join('\n');
  const walk = (dir) => {
    for (const e of readdirSync(dir, { withFileTypes: true })) {
      const p = join(dir, e.name);
      if (e.isDirectory()) walk(p);
      else if (e.name.endsWith('.ts')) {
        for (const m of readFileSync(p, 'utf8').matchAll(/\/\*!\s*([^\n]+)/g)) {
          const notice = m[1].trim();
          assert.ok(emitted.includes(notice), `legal notice dropped from the output: ${notice}`);
        }
      }
    }
  };
  walk('src/src');
});

// What api.js touches at module scope: document (lit-html), HTMLElement (lit's element base class) and window events
// (the theme state, through configureTheme). Events dispatched on window are recorded.
const dispatched = [];
const stubBrowserGlobals = () => {
  globalThis.document ??= { createTreeWalker: () => ({}), createComment: () => ({}), createElement: () => ({}) };
  globalThis.HTMLElement ??= class {};
  globalThis.addEventListener ??= () => {};
  globalThis.dispatchEvent ??= (event) => dispatched.push(event);
};

test('api.js registers and removes scripts, defaulting shouldCall to false', async () => {
  stubBrowserGlobals();
  const api = await import(new URL(`../../${wwwroot}/api.js`, import.meta.url));
  const fn = () => 'value';
  api.registerScript('default', fn);
  api.registerScript('factory', fn, true);
  assert.equal(api._getRegisteredScript('default').func, fn);
  assert.equal(api._getRegisteredScript('default').shouldCall, false);
  assert.equal(api._getRegisteredScript('factory').shouldCall, true);
  api.removeScript('default');
  assert.equal(api._getRegisteredScript('default'), undefined);
  assert.equal(typeof api.html, 'function');
});

test('api.js configureTheme announces the theme page-wide, defaulting the variant to light', async () => {
  stubBrowserGlobals();
  const api = await import(new URL(`../../${wwwroot}/api.js`, import.meta.url));
  dispatched.length = 0;
  api.configureTheme('material', 'dark');
  api.configureTheme('fluent');
  assert.deepEqual(
    dispatched.map((e) => [e.type, e.detail]),
    [
      ['igc-change-theme', { theme: 'material', themeVariant: 'dark' }],
      ['igc-change-theme', { theme: 'fluent', themeVariant: 'light' }],
    ],
  );
});

test('api.js exports the icon registry functions', async () => {
  stubBrowserGlobals();
  const api = await import(new URL(`../../${wwwroot}/api.js`, import.meta.url));
  for (const name of ['registerIcon', 'registerIconFromText', 'setIconRef']) {
    assert.equal(typeof api[name], 'function', name);
  }
});

test('api.js keeps the script registry in the shared globalThis store', async () => {
  // Contract shared with other Ignite UI for Blazor products' api.js; they write and read this store directly.
  globalThis.document ??= { createTreeWalker: () => ({}), createComment: () => ({}), createElement: () => ({}) };
  const url = new URL(`../../${wwwroot}/api.js`, import.meta.url);
  const api = await import(url);
  const store = globalThis[Symbol.for('igniteui.blazor.scripts.v1')];
  assert.ok(store.scripts instanceof Map);
  assert.ok(store.events instanceof EventTarget);

  // A foreign writer's record resolves here.
  const foreign = () => 'foreign';
  store.scripts.set('foreign', { shouldCall: true, func: foreign });
  assert.deepEqual(api._getRegisteredScript('foreign'), { shouldCall: true, func: foreign });

  // registerScript writes into the store and notifies a foreign listener.
  const seen = [];
  const listener = (e) => seen.push(e.detail);
  store.events.addEventListener('registered', listener);
  const own = () => 'own';
  api.registerScript('own', own);
  store.events.removeEventListener('registered', listener);
  assert.deepEqual(store.scripts.get('own'), { shouldCall: false, func: own });
  assert.deepEqual(seen, ['own']);

  // A second evaluation of api.js shares the registry.
  const other = await import(`${url}?copy`);
  assert.notEqual(other.registerScript, api.registerScript);
  assert.equal(other._getRegisteredScript('own').func, own);
  const late = () => 'late';
  other.registerScript('late', late);
  assert.equal(api._getRegisteredScript('late').func, late);
  api.removeScript('late');
  assert.equal(other._getRegisteredScript('late'), undefined);
});
