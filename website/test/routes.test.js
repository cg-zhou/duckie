import test from 'node:test';
import { readFile } from 'node:fs/promises';
import assert from 'node:assert/strict';
import { resolveRoute } from '../src/routes.js';
import { pages } from '../src/pages.js';
import { enableImagePaste } from '../src/image-paste.js';

const route = path => resolveRoute(new URL(path, 'https://duckie.cg-zhou.top'))?.href;

test('default page, legacy links and unknown paths', () => {
  assert.equal(route('/'), '/ip');
  assert.equal(route('/#desktop'), '/windows');
  assert.equal(route('/#changes'), '/windows');
  assert.equal(route('/tools/ip/'), '/ip');
  assert.equal(route('/missing'), undefined);
  assert.equal(route('/api/ip'), undefined);
});

test('canonical routes accept trailing slashes and query strings', () => {
  assert.deepEqual(pages.map(page => page.href), ['/ip', '/image', '/ico', '/windows']);
  for (const { href } of pages) {
    assert.equal(route(href), href);
    assert.equal(route(href + '/?from=test'), href);
  }
});

test('cached tool views do not share element IDs', async () => {
  const ids = new Set();
  for (const page of pages) {
    const { default: view } = await import('../' + page.id + '/view.js');
    const source = await readFile(new URL('../' + page.id + '/main.js', import.meta.url), 'utf8');
    for (const [, id] of source.matchAll(/root\.querySelector\('#([\w-]+)'\)/g)) {
      assert(view.content.includes('id="' + id + '"'), page.id + ': ' + id);
    }
    for (const [, id] of view.content.matchAll(/\bid="([^"]+)"/g)) {
      assert(!ids.has(id), id);
      ids.add(id);
    }
  }
});

test('paste reaches only the visible image picker', t => {
  const listeners = [];
  globalThis.document = { addEventListener: (_, listener) => listeners.push(listener) };
  globalThis.Element = class {};
  t.after(() => { delete globalThis.document; delete globalThis.Element; });
  const received = [];
  let active;
  for (const id of ['image', 'ico']) {
    enableImagePaste({
      closest: () => id !== active,
      loadFile: () => received.push(id)
    });
  }
  for (active of ['ico', 'image', 'ip']) {
    const event = {
      clipboardData: { items: [{ kind: 'file', getAsFile: () => ({ type: 'image/png' }) }] },
      preventDefault() { this.defaultPrevented = true; }
    };
    listeners.forEach(fn => fn(event));
  }
  assert.deepEqual(received, ['ico', 'image']);
});
