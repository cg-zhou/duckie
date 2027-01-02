export { default as view } from './view.js';
import 'web-booster';
import './ip.css';

export function mount(root) {
  const address = root.querySelector('#ip-result-address');
  const locationInfo = root.querySelector('#location-info');
  const copy = root.querySelector('#copy');
  const refresh = root.querySelector('#refresh');
  const status = root.querySelector('#ip-status');
  const fields = root.querySelectorAll('.ip-detail-item strong');

  function countryName(data) {
    if (Intl.DisplayNames && /^[A-Z]{2}$/.test(data.countryCode)) {
      return new Intl.DisplayNames('zh-CN', { type: 'region', fallback: 'none' }).of(data.countryCode) || data.country;
    }
    return data.country;
  }

  async function detect() {
    if (refresh.hasAttribute('disabled')) return;
    refresh.setAttribute('disabled', '');
    copy.setAttribute('disabled', '');
    address.textContent = '检测中…';
    locationInfo.hidden = true;
    status.classList.remove('error');
    status.textContent = '';
    const controller = new AbortController();
    const timeout = setTimeout(() => controller.abort(), 10000);
    try {
      const response = await fetch('/api/ip', { cache: 'no-store', signal: controller.signal });
      if (!response.ok) throw new Error('IP unavailable');
      const data = await response.json();
      if (!data.ip) throw new Error('Missing address');
      data.country = countryName(data);
      for (const field of fields) {
        const value = data[field.id.slice(3)];
        field.textContent = value || '-';
        if (value) locationInfo.hidden = false;
      }
      address.textContent = data.ip;
      copy.removeAttribute('disabled');
    } catch {
      address.textContent = '检测失败';
      status.classList.add('error');
      status.textContent = '请稍后重试';
    } finally {
      clearTimeout(timeout);
      refresh.removeAttribute('disabled');
    }
  }

  copy.addEventListener('click', async () => {
    if (copy.hasAttribute('disabled')) return;
    const ip = address.textContent;
    try {
      await navigator.clipboard.writeText(ip);
      if (address.textContent === ip) status.textContent = '已复制';
    } catch {
      if (address.textContent === ip) status.textContent = '请选中 IP 手动复制';
    }
  });
  refresh.addEventListener('click', detect);
  detect();
}
