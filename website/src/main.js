import './home.js';
import './directory.css';
import './tools.css';
import { renderDirectory } from './pages.js';
import { resolveRoute } from './routes.js';

const main = document.querySelector('main');
const notice = document.querySelector('#notice');
main.insertAdjacentHTML('beforebegin', renderDirectory());
const menu = document.querySelector('#tool-drawer');
document.querySelector('.directory-toggle').addEventListener('click', () => menu.showModal());
menu.addEventListener('click', event => {
  if (event.target === menu && event.clientX >= menu.getBoundingClientRect().right) menu.close();
});
matchMedia('(max-width: 840px)').addEventListener('change', () => menu.close());

const cache = new Map();
let navigation = 0;
let loadingTimer;

function showMessage(text) {
  if (text) {
    for (const { root } of cache.values()) root.hidden = true;
  }
  notice.hidden = !text;
  notice.textContent = text;
}

function mountPage({ view, mount }) {
  const root = document.createElement('div');
  root.className = 'tool-page-stage';
  root.innerHTML = `
    <header class="tool-page-hero">
      <h1>${view.heading}</h1>
      <p>${view.intro}</p>
    </header>
    ${view.content}`;
  main.append(root);
  try {
    mount(root);
    return { root, view };
  } catch (error) {
    root.remove();
    throw error;
  }
}

async function navigate() {
  const current = ++navigation;
  const page = resolveRoute(location);
  menu.close();
  for (const dialog of main.querySelectorAll('dialog[open]')) dialog.close();
  clearTimeout(loadingTimer);
  showMessage('');
  for (const link of document.querySelectorAll('aside a')) {
    if (link.pathname === page?.href) link.setAttribute('aria-current', 'page');
    else link.removeAttribute('aria-current');
  }
  if (!page) {
    document.title = '页面不存在 · Duckie';
    showMessage('页面不存在，请从菜单选择工具。');
    return;
  }

  if (location.pathname !== page.href) {
    history.replaceState(null, '', page.href + location.search + location.hash);
  }
  try {
    // Keep each tool mounted so switching tabs retains files and adjustments.
    if (!cache.has(page.id)) {
      loadingTimer = setTimeout(() => showMessage('正在加载…'), 500);
      const module = await page.load();
      if (current !== navigation) return;
      clearTimeout(loadingTimer);
      cache.set(page.id, mountPage(module));
    }
    const { root, view } = cache.get(page.id);
    for (const item of cache.values()) item.root.hidden = item.root !== root;
    document.title = view.title;
    document.querySelector('meta[name="description"]').content = view.description;
    showMessage('');
    if (current > 1) main.focus({ preventScroll: true });
    window.scrollTo(0, 0);
  } catch (error) {
    if (current !== navigation) return;
    clearTimeout(loadingTimer);
    console.error(error);
    showMessage('加载失败，请刷新页面后重试。');
  }
}

document.addEventListener('click', event => {
  if (event.defaultPrevented || event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
  const link = event.target.closest('a[data-route]');
  if (!link) return;
  event.preventDefault();
  if (link.href !== location.href) history.pushState(null, '', link.href);
  navigate();
});

window.addEventListener('popstate', navigate);
navigate();
