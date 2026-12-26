const headers = { 'Cache-Control': 'private, no-store', 'X-Content-Type-Options': 'nosniff' };
const error = status => new Response(null, { status, headers });

export default {
  async fetch(request, env) {
    const path = new URL(request.url).pathname;
    if (path === '/upload' && request.method === 'POST') {
      if (!env.UPLOAD_KEY || request.headers.get('Authorization') !== 'Bearer ' + env.UPLOAD_KEY)
        return error(401);
      const size = Number(request.headers.get('Content-Length'));
      if (!request.body || !Number.isSafeInteger(size) || size < 1) return error(400);
      if (size > 10 * 1024 * 1024) return error(413);
      const code = crypto.randomUUID().slice(0, 13).replace('-', '');
      const name = request.headers.get('X-Name') || 'download.bin';
      if (!/^(?:[a-zA-Z0-9._~-]|%[a-fA-F0-9]{2}){1,255}$/.test(name)) return error(400);
      const saved = await env.BUCKET.put('preview/' + code, request.body, {
        onlyIf: { etagDoesNotMatch: '*' }, customMetadata: { name }
      });
      if (!saved) return error(409);
      return Response.json({ code }, { headers });
    }
    if (request.method === 'GET' && /^\/get\/[a-f0-9]{12}$/.test(path)) {
      const object = await env.BUCKET.get('preview/' + path.slice(5));
      if (!object || Date.now() >= object.uploaded.getTime() + 7200000) return error(404);
      return new Response(object.body, { headers: {
        ...headers, 'Content-Type': 'application/octet-stream',
        'Content-Disposition': "attachment; filename*=UTF-8''" + object.customMetadata.name
      } });
    }
    return error(404);
  }
};
