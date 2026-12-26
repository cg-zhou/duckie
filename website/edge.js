import { clipboard } from './clipboard.js';

export default {
  async fetch(request, context, env) {
    const { pathname } = new URL(request.url);
    const old = pathname.match(/^\/tools\/(clipboard|pixel|ip)\/?$/);
    if (old) {
      const url = new URL(request.url);
      url.pathname = '/' + old[1] + '/';
      return Response.redirect(url.href, 308);
    }
    if (pathname.startsWith('/api/clipboard/')) {
      return clipboard(request, pathname, env || context?.env || context || {});
    }
    if (pathname !== '/api/ip') {
      return new Response('404 · 页面不存在', { status: 404, headers: { 'Content-Type': 'text/plain; charset=utf-8' } });
    }
    const headers = {
      'Content-Type': 'application/json; charset=utf-8',
      'Cache-Control': 'private, no-store',
      'X-Robots-Tag': 'noindex',
      'Cross-Origin-Resource-Policy': 'same-origin'
    };
    if (request.method !== 'GET') {
      return new Response(null, { status: 405, headers: { ...headers, Allow: 'GET' } });
    }
    const info = request.info;
    if (!info?.remote_addr) return new Response('{}', { status: 503, headers });

    return new Response(JSON.stringify({
      ip: info.remote_addr,
      countryCode: info.ip_country_id,
      country: info.ip_country_en,
      region: info.ip_region_en,
      city: info.ip_city_en,
      isp: info.ip_isp_en
    }), { headers });
  }
};
