import { requestObject } from './r2.js';

const headers = {
  'Cache-Control': 'private, no-store',
  'X-Content-Type-Options': 'nosniff',
  'Cross-Origin-Resource-Policy': 'same-origin'
};
const error = status => new Response(null, { status, headers });
const limit = 10 * 1024 * 1024;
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

export async function clipboard(request, path, env) {
  const upload = path === '/api/clipboard/upload';
  const match = path.match(/^\/api\/clipboard\/get\/([0-9a-f]{12})$/);
  if (!upload && !match) return error(404);
  if (request.method !== (upload ? 'POST' : 'GET')) return error(405);
  env = await runtimeConfig(env);
  const missing = required.filter(key => !env[key]);
  if (env.R2_ACCOUNT_ID && !/^[a-f0-9]{32}$/.test(env.R2_ACCOUNT_ID)) missing.push('R2_ACCOUNT_ID');
  if (missing.length) {
    return new Response(null, {
      status: 503, headers: { ...headers, 'X-Config-Required': missing.join(', ') }
    });
  }

  try {
    if (upload) {
      if (request.headers.get('Authorization') !== 'Bearer ' + env.UPLOAD_KEY) return error(401);
      const size = Number(request.headers.get('Content-Length'));
      if (!Number.isSafeInteger(size) || size < 1) return error(400);
      if (size > limit) return error(413);
      const name = request.headers.get('X-Name') || 'download.bin';
      if (!/^(?:[a-zA-Z0-9._~-]|%[a-fA-F0-9]{2}){1,255}$/.test(name)) return error(400);
      const body = await request.arrayBuffer();
      if (body.byteLength !== size) return error(400);
      const code = Array.from(crypto.getRandomValues(new Uint8Array(6)),
        byte => byte.toString(16).padStart(2, '0')).join('');
      const saved = await requestObject(env, code, body, name);
      if (!saved.ok) return error(saved.status === 412 ? 409 : 502);
      return new Response(JSON.stringify({ code }), {
        headers: { ...headers, 'Content-Type': 'application/json' }
      });
    }

    const object = await requestObject(env, match[1]);
    if (!object.ok) return error(object.status === 404 ? 404 : 502);
    const uploaded = Date.parse(object.headers.get('Last-Modified'));
    if (!Number.isFinite(uploaded) || Date.now() >= uploaded + 7200000) {
      await object.body?.cancel();
      return error(404);
    }
    return new Response(object.body, { headers: {
      ...headers, 'Content-Type': 'application/octet-stream',
      'Content-Disposition': object.headers.get('Content-Disposition') ||
        "attachment; filename*=UTF-8''download.bin"
    } });
  } catch {
    return error(502);
  }
}
