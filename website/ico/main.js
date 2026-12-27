import 'web-booster';
import '../src/home.js';
import '../src/directory.css';
import '../src/tools.css';
import './icon.css';
import { drawIcon, downloadIcon } from '../src/icon.js';
import { enableImagePaste } from '../src/image-paste.js';

const picker = document.querySelector('wb-file-picker');
const controls = document.querySelector('#controls');
const sizes = document.querySelector('#sizes');
const padding = document.querySelector('#padding');
const status = document.querySelector('#status');
const download = document.querySelector('#download');
let source;
let name;

enableImagePaste(picker);

function render() {
  document.querySelector('output').value = padding.value + '%';
  for (const label of sizes.querySelectorAll('label')) {
    const size = Number(label.querySelector('input').value);
    label.querySelector('canvas').replaceWith(drawIcon(source, size, Number(padding.value)));
  }
  status.textContent = '';
}

picker.addEventListener('change', event => {
  controls.hidden = true;
  source = null;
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
  controls.hidden = false;
});

padding.addEventListener('input', render);
sizes.addEventListener('change', () => {
  download.disabled = !sizes.querySelector(':checked');
  status.textContent = download.disabled ? '请至少选择一个尺寸。' : '';
});

download.addEventListener('click', async () => {
  const selected = [...sizes.querySelectorAll(':checked')].map(input => input.closest('label').querySelector('canvas'));
  picker.setAttribute('disabled', '');
  controls.disabled = true;
  status.textContent = '正在生成…';
  try {
    await downloadIcon(selected, name);
    status.textContent = '已生成包含 ' + selected.length + ' 个尺寸的 ICO 文件。';
  } catch {
    status.textContent = '生成失败，请重试。';
  } finally {
    controls.disabled = false;
    picker.removeAttribute('disabled');
  }
});
