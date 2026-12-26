import test from 'node:test';
import assert from 'node:assert/strict';
import edge from '../edge.js';

const env = {
  R2_ACCOUNT_ID: 'a'.repeat(32), R2_ACCESS_KEY_ID: 'test',
  R2_SECRET_ACCESS_KEY: 'example', UPLOAD_KEY: 'local'
};
const base = 'https://example.org/api/clipboard/';
function upload(size, key = 'local') {
  return new Request(base + 'upload', {
    method: 'POST', body: new Uint8Array([0, 255]),
    headers: { Authorization: 'Bearer ' + key, 'Content-Length': String(size), 'X-Name': 'test.bin' }
  });
}

test('rejects missing config, unauthorized, oversized and mismatched bodies', async () => {
  const unavailable = await edge.fetch(upload(2), {}, { ...env, R2_ACCOUNT_ID: 'invalid' });
  assert.equal(unavailable.status, 503);
  assert.equal(unavailable.headers.get('X-Config-Required'), 'R2_ACCOUNT_ID');
  for (const [request, status] of [[upload(2, 'wrong'), 401], [upload(10485761), 413], [upload(3), 400]]) {
    assert.equal((await edge.fetch(request, {}, env)).status, status);
  }
});

test('signed binary upload, download and expiry with mocked R2', async t => {
  let stored, url, modified = Date.now();
  t.mock.method(globalThis, 'fetch', async (target, options) => {
    if (options.method === 'PUT') {
      stored = options;
      url = target;
      return new Response(null);
    }
    if (url !== target) return new Response(null, { status: 404 });
    return new Response(stored.body, { headers: {
      'Content-Disposition': stored.headers['Content-Disposition'],
      'Last-Modified': new Date(modified).toUTCString()
    } });
  });
  const { code } = await (await edge.fetch(upload(2), {}, env)).json();
  assert.match(code, /^[a-f0-9]{12}$/);
  assert.equal(url, 'https://' + env.R2_ACCOUNT_ID + '.r2.cloudflarestorage.com/duckie-clipboard/preview/' + code);
  assert.match(stored.headers.Authorization, /^AWS4-HMAC-SHA256 /);
  assert.equal(stored.headers['If-None-Match'], '*');
  const read = () => edge.fetch(new Request(base + 'get/' + code), {}, env);
  const result = await read();
  assert.match(result.headers.get('Content-Disposition'), /test.bin$/);
  assert.deepEqual([...new Uint8Array(await result.arrayBuffer())], [0, 255]);
  modified -= 7200000;
  assert.equal((await read()).status, 404);
});
