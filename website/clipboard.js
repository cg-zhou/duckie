import { requestObject, tag } from './r2.js';

const headers = {
  'Cache-Control': 'private, no-store',
  'X-Content-Type-Options': 'nosniff',
  'Cross-Origin-Resource-Policy': 'same-origin'
};
const error = (status, stage) => new Response(null, { status, headers: stage ? { ...headers, 'X-Transfer-Error': stage } : headers });
const limit = 100_000_000;
const chunk = 8_000_000;
const hours = { a: 2, b: 24, c: 72 };
const required = ['R2_ACCOUNT_ID', 'R2_ACCESS_KEY_ID', 'R2_SECRET_ACCESS_KEY', 'UPLOAD_KEY'];

async function runtimeConfig(env) {
  if (required.every(key => env[key])) return env;
  // ESA also exposes function variables through its runtime module.
  try {
    const moduleName = 'alibaba:workers';
    const runtime = await import(/* @vite-ignore */ moduleName);
    return Object.fromEntries(required.map(key => [key, env[key] || runtime.env?.[key]]));
  } catch {
    return env;
  }
}

const json = data => new Response(JSON.stringify(data), {
  headers: { ...headers, 'Content-Type': 'application/json' }
});
const key = code => (code.length === 11 && code[0] === 'c' ? 'transfers/' : 'preview/') + code;

// R2 conditional writes serialize admissions across ESA locations.
async function admit(env, ip) {
  const path = 'preview/rate/' + await tag(env, 'ip:' + ip);
  for (let i = 0; i < 5; i++) {
    const current = await requestObject(env, path).catch(() => null);
    if (!current) throw Error('quota-read-fetch');
    if (!current.ok && current.status !== 404) throw Error('quota-read-' + current.status);
    const now = Date.now();
    const saved = current.ok ? await current.json().catch(() => { throw Error('quota-read-data'); }) : [];
    const recent = saved.filter(time => time > now - 3600000);
    if (recent.length >= 10) return false;
    const condition = current.ok ? { 'If-Match': current.headers.get('etag') } : { 'If-None-Match': '*' };
    const result = await requestObject(env, path, 'PUT', JSON.stringify([...recent, now]), condition).catch(() => null);
    if (!result) throw Error('quota-write-fetch');
    if (result.ok) return true;
    if (result.status !== 412 && result.status !== 409) throw Error('quota-write-' + result.status);
  }
  return false;
}

async function begin(request, env) {
  const ip = request.info?.remote_addr;
  if (!ip) return error(503);
  const size = Number(request.headers.get('X-Size'));
  const expiry = request.headers.get('X-Expiry');
  const name = request.headers.get('X-Name') || 'download.bin';
  if (!Number.isSafeInteger(size) || size < 1 || !Object.hasOwn(hours, expiry) ||
      !/^(?:[a-zA-Z0-9._~-]|%[a-fA-F0-9]{2}){1,255}$/.test(name)) return error(400);
  if (size > limit) return error(413);
  const large = size > chunk;
  if (Number(request.headers.get('Content-Length')) !== (large ? 0 : size)) return error(400);
  if (!await admit(env, ip)) return error(429);
  const code = expiry + Array.from(crypto.getRandomValues(new Uint8Array(5)),
    byte => byte.toString(16).padStart(2, '0')).join('');
  const meta = {
    'Content-Type': 'application/octet-stream',
    'Content-Disposition': "attachment; filename*=UTF-8''" + name
  };
  if (!large) {
    const body = await request.arrayBuffer();
    if (body.byteLength !== size) return error(400);
    const saved = await requestObject(env, key(code), 'PUT', body, { ...meta, 'If-None-Match': '*' });
    return saved.ok ? json({ code }) : error(502);
  }
  const start = await requestObject(env, key(code), 'POST', undefined, meta, 'uploads=');
  if (!start.ok) return error(502, 'start-' + start.status);
  const id = (await start.text()).match(/<UploadId>([^<]+)<\/UploadId>/)?.[1];
  if (!id) return error(502, 'upload-id');
  const token = JSON.stringify({ code, size, id, until: Date.now() + 3600000 });
  return json({ token, signature: await tag(env, 'session:' + token), chunk });
}

async function multipart(request, env, finish) {
  const token = request.headers.get('X-Session');
  if (!token || await tag(env, 'session:' + token) !== request.headers.get('X-Signature')) return error(403);
  const { code, size, id, until } = JSON.parse(token);
  if (Date.now() >= until) return error(410);
  const count = Math.ceil(size / chunk);
  const query = 'uploadId=' + encodeURIComponent(id);
  const bytes = Number(request.headers.get('Content-Length'));
  if (!finish) {
    const n = Number(request.headers.get('X-Part'));
    if (!Number.isInteger(n) || n < 1 || n > count || bytes !== Math.min(chunk, size - (n - 1) * chunk))
      return error(400);
    const data = await request.arrayBuffer();
    if (data.byteLength !== bytes) return error(400);
    const part = await requestObject(env, key(code), 'PUT', data, {}, 'partNumber=' + n + '&' + query);
    return part.ok ? json({ etag: part.headers.get('etag') }) : error(502);
  }
  if (!bytes || bytes > 2048) return error(400);
  const parts = await request.json().catch(() => null);
  if (!Array.isArray(parts) || parts.length !== count ||
      parts.some(t => typeof t !== 'string' || !/^"?[a-f0-9]{32}"?$/i.test(t))) return error(400);
  const xml = '<CompleteMultipartUpload>' + parts.map((etag, i) =>
    '<Part><PartNumber>' + (i + 1) + '</PartNumber><ETag>' + etag + '</ETag></Part>').join('') +
    '</CompleteMultipartUpload>';
  const result = await requestObject(env, key(code), 'POST', xml,
    { 'Content-Type': 'application/xml', 'If-None-Match': '*' }, query);
  return result.ok && (await result.text()).includes('CompleteMultipartUploadResult') ? json({ code }) : error(502);
}

async function readObject(env, code, info, request) {
  const part = new URL(request.url).searchParams.get('part');
  const range = {};
  if (!info && part !== null) {
    if (!/^(?:[0-9]|1[0-9]|2[0-4])$/.test(part)) return error(400);
    const start = Number(part) * 4000000;
    range.Range = 'bytes=' + start + '-' + (start + 3999999);
  }
  const object = await requestObject(env, key(code), info ? 'HEAD' : 'GET', undefined, range);
  if (!object.ok) return error(object.status === 404 ? 404 : 502);
  const uploaded = Date.parse(object.headers.get('Last-Modified'));
  const expiryDate = uploaded + (code.length === 12 ? 2 : hours[code[0]]) * 3600000;
  if (!Number.isFinite(expiryDate) || Date.now() >= expiryDate) {
    await object.body?.cancel();
    return error(410);
  }
  const disposition = object.headers.get('Content-Disposition') || "attachment; filename*=UTF-8''download.bin";
  if (info) {
    const name = decodeURIComponent(disposition.split("''")[1] || 'download.bin');
    const size = Number(object.headers.get('Content-Length'));
    const mimetype = size <= 100000 && /\.txt$/i.test(name) ? 'text/plain'
      : size <= chunk && /\.(png|gif|webp|jpe?g)$/i.test(name) ? 'image/preview' : '';
    return json({ fileInfo: { name, size, expiryDate, mimetype, path: '/api/clipboard/get/' + code } });
  }
  if (range.Range && object.status !== 206) return error(502);
  return new Response(object.body, { headers: {
    ...headers, 'Content-Type': 'application/octet-stream', 'Content-Disposition': disposition
  } });
}

export async function clipboard(request, path, env) {
  const action = path.slice('/api/clipboard/'.length);
  const match = action.match(/^(get|info)\/([abc][0-9a-f]{10}|[0-9a-f]{12})$/);
  if (!match && !['upload', 'part', 'finish'].includes(action)) return error(404);
  if (request.method !== (match ? 'GET' : 'POST')) return error(405);
  env = await runtimeConfig(env);
  const missing = required.filter(key => !env[key]);
  if (env.R2_ACCOUNT_ID && !/^[a-f0-9]{32}$/.test(env.R2_ACCOUNT_ID)) missing.push('R2_ACCOUNT_ID');
  if (missing.length) return new Response(null, {
    status: 503, headers: { ...headers, 'X-Config-Required': missing.join(', ') }
  });
  try {
    if (match) return await readObject(env, match[2], match[1] === 'info', request);
    if (action === 'upload') return await begin(request, env);
    return await multipart(request, env, action === 'finish');
  } catch (e) {
    return error(502, /^quota-(read|write)-([0-9]{3}|fetch|data)$/.test(e.message) ? e.message : 'storage');
  }
}
