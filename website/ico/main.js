export { default as view } from './view.js';
import 'web-booster';
import './icon.css';
import { drawIcon, downloadIcon } from '../src/icon.js';
import { enableImagePaste } from '../src/image-paste.js';

export function mount(root) {
  const picker = root.querySelector('wb-file-picker');
  const controls = root.querySelector('#controls');
  const sizes = root.querySelector('#sizes');
  const padding = root.querySelector('#padding');
  const status = root.querySelector('#status');
  const download = root.querySelector('#ico-download-file');
  let source;
  let name;

  enableImagePaste(picker);

  const preview = root.querySelector('.icon-preview');
  const all = root.querySelector('#ico-all');
  const options = [...sizes.querySelectorAll('input')];
  let hovered;

  function draw(size) {
    return drawIcon(source, Number(size), Number(padding.value));
  }

  function showPreview() {
    const focused = sizes.querySelector('input:focus-visible');
    for (const input of options) {
      input.parentElement.classList.toggle('is-previewing', Boolean(source) && input === (hovered || focused));
    }
    if (!source) {
      preview.textContent = '图标预览';
      return;
    }
    const active = hovered || focused || options.findLast(input => input.checked);
    const size = active?.value || 256;
    preview.replaceChildren(draw(size));
    preview.setAttribute('aria-label', `图标预览 ${size} × ${size}`);
  }

  function render() {
    const count = options.filter(input => input.checked).length;
    all.checked = count === options.length;
    all.indeterminate = count > 0 && !all.checked;
    download.toggleAttribute('disabled', !source || !count);
    if (source) status.textContent = count ? '' : '请至少选择一个尺寸。';
    root.querySelector('output').value = padding.value + '%';
    showPreview();
  }

  for (const input of options) {
    input.parentElement.addEventListener('pointerenter', event => {
      if (event.pointerType !== 'mouse') return;
      hovered = input;
      showPreview();
    });
  }
  sizes.addEventListener('pointerleave', () => {
    if (!hovered) return;
    hovered = null;
    showPreview();
  });
  sizes.addEventListener('focusin', showPreview);
  sizes.addEventListener('focusout', showPreview);
  all.addEventListener('change', () => {
    for (const input of options) input.checked = all.checked;
    render();
  });

  render();

  picker.addEventListener('change', event => {
    source = null;
    render();
    status.textContent = event.detail.file ? '正在读取图片…' : '';
  });

  picker.addEventListener('preview', ({ detail }) => {
    if (!detail.image) {
      status.textContent = '无法读取图片，请重新选择。';
      return;
    }
    source = detail.image;
    name = detail.file.name;
    render();
  });

  padding.addEventListener('input', render);
  sizes.addEventListener('change', render);

  download.addEventListener('click', async () => {
    if (download.hasAttribute('disabled')) return;
    const selected = options.filter(input => input.checked).map(input => draw(input.value));
    picker.setAttribute('disabled', '');
    controls.disabled = true;
    download.setAttribute('disabled', '');
    status.textContent = '正在生成…';
    try {
      await downloadIcon(selected, name);
      status.textContent = '已生成包含 ' + selected.length + ' 个尺寸的 ICO 文件。';
    } catch {
      status.textContent = '生成失败，请重试。';
    } finally {
      controls.disabled = false;
      download.removeAttribute('disabled');
      picker.removeAttribute('disabled');
    }
  });
}
