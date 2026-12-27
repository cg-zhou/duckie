export const pages = [
  {
    id: 'ip', name: 'IP 查询',
    icon: 'M3 12h18 M12 3a9 9 0 1 0 0 18 9 9 0 1 0 0-18 M12 3q-8 9 0 18 8-9 0-18'
  },
  {
    id: 'image', name: '图像处理',
    icon: 'M3 3h18v18H3z M3 17l5-5 4 4 4-5 5 5 M15 7h1v1h-1z'
  },
  {
    id: 'ico', name: '图片转 ICO',
    icon: 'M4 3h16v18H4z M8 8h8v8H8z'
  },
  {
    id: 'windows', name: 'Windows 版',
    icon: 'M3 4h18v13H3z M12 17v4 M8 21h8'
  }].map(page => ({ ...page, href: '/' + page.id + '/' }));

function icon(path) {
  return `<svg aria-hidden="true" width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-linejoin="round" stroke-linecap="round" stroke-width="1.7"><path d="${path}"/></svg>`;
}

export function renderDirectory(html, path) {
  const links = pages.map(page => {
    const current = path.startsWith(page.href) ? ' aria-current="page"' : '';
    return `<a href="${page.href}"${current}>${icon(page.icon)}${page.name}</a>`;
  }).join('\n');
  const nav = `<nav aria-label="工具导航">${links}</nav>`;
  return html.replace('<!-- tool-nav -->', `<aside>${nav}<details><summary>切换工具</summary>${nav}</details></aside>`);
}
