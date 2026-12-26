import { requestObject } from './r2.js';

const headers = {
  'Cache-Control': 'private, no-store',
  'X-Content-Type-Options': 'nosniff',
  'Cross-Origin-Resource-Policy': 'same-origin'
};
const error = status => new Response(null, { status, headers });
const limit = 10 * 1024 * 1024;

export async function clipboard(request, path, env) {
  const upload = path === '/api/clipboard/upload';
  const match = path.match(/^\/api\/clipboard\/get\/([0-9a-f]{12})$/);
  if (!upload && !match) return error(404);
  if (request.method !== (upload ? 'POST' : 'GET')) return error(405);
  if (!/^[a-f0-9]{32}$/.test(env.R2_ACCOUNT_ID) || !env.R2_ACCESS_KEY_ID ||
      !env.R2_SECRET_ACCESS_KEY || !env.UPLOAD_KEY) return error(503);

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
