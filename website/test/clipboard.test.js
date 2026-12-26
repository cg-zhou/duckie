import test from 'node:test';
import assert from 'node:assert/strict';
import edge from '../edge.js';
import { send } from '../clipboard/send.js';

const env = {
  R2_ACCOUNT_ID: 'a'.repeat(32), R2_ACCESS_KEY_ID: 'test',
  R2_SECRET_ACCESS_KEY: 'example', UPLOAD_KEY: 'local'
};
const base = 'https://example.org/api/clipboard/';
function upload(size = 2, expiry = 'a', ip = '192.0.2.1') {
  const request = new Request(base + 'upload', {
    method: 'POST', body: new Uint8Array([0, 255]),
    headers: { 'X-Size': size, 'X-Expiry': expiry, 'Content-Length': 2, 'X-Name': 'test.bin' }
  });
  request.info = { remote_addr: ip };
  return request;
}
const run = req => edge.fetch(req, {}, env);

function storage(t) {
  const files = new Map();
  t.mock.method(globalThis, 'fetch', async (target, options) => {
    if (target.startsWith('/api/')) {
      const request = new Request('https://example.org' + target, options);
      request.info = { remote_addr: '192.0.2.1' };
      request.headers.set('Content-Length', new Blob([options.body || '']).size);
      const response = await run(request);
      return response;
    }
    assert.match(options.headers.Authorization, /^AWS4-HMAC-SHA256 /);
    if (target.endsWith('?uploads=')) return new Response('<UploadId>test-id</UploadId>');
    if (target.includes('partNumber=')) {
      files.set(target, options.body.byteLength);
      return new Response(null, { headers: { etag: 'a'.repeat(32) } });
    }
    if (target.endsWith('?uploadId=test-id')) return new Response('<CompleteMultipartUploadResult/>');
    const existing = files.get(target);
    if (options.method === 'PUT') {
      if (existing && options.headers['If-Match'] !== existing.headers.etag) return new Response(null, { status: 412 });
      files.set(target, { body: options.body, headers: {
        'Content-Disposition': options.headers['Content-Disposition'],
        'Content-Length': options.body.byteLength, etag: crypto.randomUUID(),
        'Last-Modified': new Date().toUTCString()
      } });
      return new Response(null);
    }
    return existing ? new Response(existing.body, existing) : new Response(null, { status: 404 });
  });
  return files;
}

test('rejects oversized files, invalid expiry, unsigned parts and missing config', async () => {
  assert.equal((await edge.fetch(upload())).status, 503);
  assert.equal((await run(upload(100000001))).status, 413);
  assert.equal((await run(upload(2, 'd'))).status, 400);
  assert.equal((await run(new Request(base + 'part', { method: 'POST' }))).status, 403);
});

test('rolling 10 admissions per IP, including concurrent writes', async t => {
  storage(t);
  for (let i = 0; i < 9; i++) assert.equal((await run(upload())).status, 200);
  const attempts = await Promise.all([run(upload()), run(upload())]);
  assert.deepEqual(attempts.map(r => r.status).sort(), [200, 429]);
  assert.equal((await run(upload(2, 'a', '192.0.2.2'))).status, 200);
  const later = Date.now() + 3600001;
  t.mock.method(Date, 'now', () => later);
  assert.equal((await run(upload())).status, 200);
});

test('binary retrieval and all three expiration times', async t => {
  const files = storage(t);
  for (const [expiry, hours] of Object.entries({ a: 2, b: 24, c: 72 })) {
    const { code } = await (await run(upload(2, expiry))).json();
    const read = () => run(new Request(base + 'get/' + code));
    assert.deepEqual([...new Uint8Array(await (await read()).arrayBuffer())], [0, 255]);
    const item = [...files].find(([url]) => url.endsWith('/' + code))[1];
    item.headers['Last-Modified'] = new Date(Date.now() - hours * 3600000).toUTCString();
    assert.equal((await read()).status, 410);
  }
});

test('100 MB produces 13 parts but only one admission', async t => {
  const files = storage(t);
  const code = await send(new File([new Uint8Array(100000000)], '测试.bin'), '3days', false, () => {});
  assert.match(code, /^c[0-9a-f]{10}$/);
  const sizes = [...files.values()].filter(v => typeof v === 'number');
  assert.equal(sizes.length, 13);
  assert.equal(sizes.reduce((a,b) => a+b), 100000000);
  assert.equal(JSON.parse([...files.values()][0].body).length, 1);
});

test('old tool links preserve query parameters', async () => {
  for (const tool of ['ip', 'clipboard', 'pixel']) {
    const response = await run(new Request('https://example.org/tools/' + tool + '/?code=123'));
    assert.equal(response.headers.get('Location'), 'https://example.org/' + tool + '/?code=123');
  }
});

test('a transient gateway failure retries the same part, not admission', async t => {
  const actions = [];
  t.mock.method(globalThis, 'fetch', async (url, options) => {
    actions.push([url.split('/').pop(), options.headers['X-Part']]);
    if (actions.length === 1) return Response.json({ token: 'session', signature: 'proof', chunk: 4 });
    if (actions.length === 2) return new Response(null, { status: 504 });
    return Response.json({ etag: 'tag', code: 'abc' });
  });
  await send(new File(['data'], 'test'), '1day', false, () => {});
  assert.deepEqual(actions, [['upload', undefined], ['part', '1'], ['part', '1'], ['finish', undefined]]);
});
