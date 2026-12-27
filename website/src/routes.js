import { pages } from './pages.js';

export function resolveRoute(url) {
  const path = url.pathname.replace(/\/$/, '') || '/';
  const desktop = path === '/' && ['#desktop', '#changes'].includes(url.hash);
  const target = desktop ? '/windows' : path === '/' || path === '/tools/ip' ? '/ip' : path;
  return pages.find(page => page.href === target);
}
