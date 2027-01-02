export { default as view } from './view.js';
import 'web-booster';
import './style.css';

export async function mount(root) {
  try {
    const response = await fetch('/release.json', { cache: 'no-cache' });
    if (!response.ok) throw new Error('Release unavailable');
    const data = await response.json();
    if (data.available && /^\d+\.\d+\.\d+$/.test(data.version)
        && /^[a-f0-9]{64}$/.test(data.sha256)
        && data.downloadUrl === `/downloads/v${data.version}/Duckie-v${data.version}.zip`
        && data.checksumUrl === `/downloads/v${data.version}/SHA256SUMS.txt`) {
      const download = root.querySelector('#download');
      download.setAttribute('href', data.downloadUrl);
      download.textContent = '下载 Windows 版 ZIP';
      root.querySelector('#release-history').hidden = false;
      const releaseNote = root.querySelector('#release-note');
      releaseNote.hidden = false;
      releaseNote.textContent = `v${data.version} · ZIP ${(data.size / 1024).toFixed(0)} KiB`;
    }
  } catch {
    // The fallback is an actual releases page, never a broken or placeholder download.
    const releaseNote = root.querySelector('#release-note');
    releaseNote.hidden = false;
    releaseNote.textContent = '本站下载暂不可用';
  }
}
