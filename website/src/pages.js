export const pages = [
  {
    id: 'ip',
    name: 'IP 查询',
    group: '网络工具',
    icon: 'M3 12h18 M12 3a9 9 0 1 0 0 18 9 9 0 1 0 0-18 M12 3C7 8 7 16 12 21C17 16 17 8 12 3',
    load: () => import('../ip/main.js')
  },
  {
    id: 'image',
    name: '图像处理',
    group: '图像工具',
    icon: 'M4 7h6m4 0h6M4 17h2m4 0h10M14 7a2 2 0 1 1-4 0 2 2 0 1 1 4 0M10 17a2 2 0 1 1-4 0 2 2 0 1 1 4 0',
    load: () => import('../image/main.js')
  },
  {
    id: 'ico',
    name: '图片转 ICO',
    group: '图像工具',
    icon: 'M5 3h14a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2Z M3 17l5-5 4 4 3-3 6 6M17 8a1.5 1.5 0 1 1-3 0 1.5 1.5 0 1 1 3 0',
    load: () => import('../ico/main.js')
  },
  {
    id: 'windows',
    name: 'Windows 版',
    group: '桌面应用',
    icon: 'M3 4h7v7H3z M14 4h7v7h-7z M3 15h7v6H3z M14 15h7v6h-7z',
    load: () => import('../windows/main.js')
  }
].map(page => ({ ...page, href: '/' + page.id }));

function icon(path) {
  return `<svg aria-hidden="true" width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-linejoin="round" stroke-linecap="round" stroke-width="1.7"><path d="${path}"/></svg>`;
}

export function renderDirectory() {
  const groups = Object.groupBy(pages, page => page.group);
  const sections = Object.entries(groups).map(([name, items]) => {
    const links = items.map(page =>
      `<a href="${page.href}" data-route>${icon(page.icon)}${page.name}</a>`
    ).join('');
    return `<section><h2>${name}</h2>${links}</section>`;
  }).join('');
  const nav = `<nav aria-label="工具导航">${sections}</nav>`;
  return `<aside class="directory">
    ${nav}
    <button class="directory-toggle" aria-haspopup="dialog" aria-controls="tool-drawer">
      ${icon('M3 6h18M3 12h18M3 18h18')}切换工具
    </button>
    <dialog id="tool-drawer" aria-label="切换工具">
      <form method="dialog"><strong>切换工具</strong>
        <button aria-label="关闭菜单">${icon('M6 6l12 12M6 18L18 6')}</button>
      </form>
      ${nav}
    </dialog>
  </aside>`;
}
