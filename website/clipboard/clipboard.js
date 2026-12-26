import 'web-booster/styles.css';
import { showMessage } from 'web-booster';
import '../src/home.css';
import '../src/tools.css';
import './clipboard.css';
import QRCode from './qrcode.js';
import { send } from './send.js';
import { download } from './download.js';

(function () {
  let currentLookupInfo = null;

  const homeView = document.getElementById('clipboard-home');
  const uploadResultView = document.getElementById('upload-result');
  const lookupResultView = document.getElementById('lookup-result-view');
  const uploadForm = document.getElementById('upload-form');
  const uploadSubmitButton = document.getElementById('upload-submit');
  const uploadStatus = document.getElementById('upload-status');
  const uploadCode = document.getElementById('upload-code');
  const uploadExpiryLabel = document.getElementById('upload-expiry-label');
  const copyCodeButton = document.getElementById('copy-code');
  const copyLinkButton = document.getElementById('copy-link');
  const uploadLink = document.getElementById('upload-link');
  const uploadQrCode = document.getElementById('upload-qrcode');
  const qrCodeStatus = document.getElementById('qrcode-status');
  const newTransferButton = document.getElementById('new-transfer');
  const lookupForm = document.getElementById('lookup-form');
  const lookupSubmitButton = document.getElementById('lookup-submit');
  const codeInput = document.getElementById('code-input');
  const lookupStatus = document.getElementById('lookup-status');
  const lookupBackButton = document.getElementById('back-to-home');
  const fileInfo = document.getElementById('file-info');
  const fileName = document.getElementById('file-name');
  const fileSize = document.getElementById('file-size');
  const fileExpiryTime = document.getElementById('file-expiry-time');
  const downloadLink = document.getElementById('download-link');
  const textPreview = document.getElementById('text-preview');
  const copyTextButton = document.getElementById('copy-text');
  const imagePreview = document.getElementById('image-preview');
  const filePicker = document.getElementById('file-picker');
  const textInput = document.getElementById('text-input');
  const expirySelect = document.getElementById('expiry-select');

  function notify(type, message) {
    showMessage({ type, text: message });
  }

  function setStatus(element, message, isError) {
    element.textContent = message || '';
    element.classList.toggle('error', Boolean(isError));
  }

  function setBusy(button, busy, busyText, idleText) {
    button.toggleAttribute('disabled', busy);
    button.toggleAttribute('aria-busy', busy);
    button.textContent = busy ? busyText : idleText;
  }

  function showView(view) {
    homeView.hidden = view !== 'home';
    uploadResultView.hidden = view !== 'upload-result';
    lookupResultView.hidden = view !== 'lookup-result';
    document.querySelector('.clipboard-content').scrollTo({ top: 0, behavior: 'smooth' });
  }

  function formatDate(value) {
    return value ? new Date(value).toLocaleString('zh-CN') : '-';
  }

  function formatFileSize(bytes) {
    if (!Number.isFinite(bytes)) return '-';
    const units = ['B', 'KB', 'MB', 'GB', 'TB'];
    let value = bytes;
    let unitIndex = 0;
    while (value >= 1000 && unitIndex < units.length - 1) {
      value /= 1000;
      unitIndex += 1;
    }
    return `${value.toFixed(value >= 100 || unitIndex === 0 ? 0 : 1)} ${units[unitIndex]}`;
  }

  function resetLookupResult() {
    currentLookupInfo = null;
    fileInfo.hidden = true;
    downloadLink.hidden = true;
    delete downloadLink.dataset.downloadUrl;
    textPreview.hidden = true;
    textPreview.textContent = '';
    copyTextButton.hidden = true;
    imagePreview.hidden = true;
    imagePreview.removeAttribute('src');
  }

  function resetFileChoice() {
    filePicker.clear();
  }

  function resetHome() {
    const url = new URL(window.location.href);
    if (url.searchParams.has('code')) {
      url.searchParams.delete('code');
      window.history.replaceState(null, '', url);
    }
    uploadForm.reset();
    expirySelect.value = '2hours';
    lookupForm.reset();
    resetFileChoice();
    resetLookupResult();
    setStatus(uploadStatus, '', false);
    setStatus(lookupStatus, '', false);
    showView('home');
  }

  function expiryDescription(formData) {
    const value = formData.get('expiryTime') || '2hours';
    if (value === '1day') return '内容将在 24 小时后过期';
    if (value === '3days') return '内容将在 3 天后过期';
    return '内容将在 2 小时后过期';
  }

  uploadSubmitButton.addEventListener('click', function () {
    uploadForm.requestSubmit();
  });

  lookupSubmitButton.addEventListener('click', function () {
    lookupForm.requestSubmit();
  });

  filePicker.addEventListener('change', function (event) {
    filePicker.removeAttribute('aria-invalid');
    textInput.removeAttribute('aria-invalid');
    if (event.detail.file) textInput.value = '';
    setStatus(uploadStatus, '', false);
  });

  document.addEventListener('paste', function (event) {
    if (homeView.hidden || uploadSubmitButton.hasAttribute('disabled') || event.defaultPrevented) return;
    const target = event.target;
    if (target instanceof Element && target.closest('input, textarea, [contenteditable]') && target !== textInput) return;

    const items = event.clipboardData && event.clipboardData.items;
    if (!items) return;
    const clipboardFile = Array.from(items)
      .filter(function (item) { return item.kind === 'file'; })
      .map(function (item) { return item.getAsFile(); })
      .find(function (file) { return Boolean(file); });
    if (!clipboardFile) return;

    let file = clipboardFile;
    if (!file.name || !file.name.trim()) {
      const timestamp = new Date();
      const date = timestamp.getFullYear() +
        String(timestamp.getMonth() + 1).padStart(2, '0') +
        String(timestamp.getDate()).padStart(2, '0');
      const time = [timestamp.getHours(), timestamp.getMinutes(), timestamp.getSeconds()]
        .map(function (value) { return String(value).padStart(2, '0'); }).join('');
      const extension = { 'image/png': 'png', 'image/jpeg': 'jpg', 'image/webp': 'webp', 'image/gif': 'gif', 'image/bmp': 'bmp' }[file.type];
      const name = `${file.type.startsWith('image/') ? '图片' : '文件'}-${date}-${time}${extension ? '.' + extension : ''}`;
      file = new File([file], name, { type: file.type, lastModified: file.lastModified });
    }
    if (filePicker.loadFile(file)) event.preventDefault();
    setStatus(uploadStatus, '', false);
  });

  textInput.addEventListener('input', function () {
    textInput.removeAttribute('aria-invalid');
    if (textInput.value.length > 0 && filePicker.file) {
      resetFileChoice();
    }
  });

  codeInput.addEventListener('input', function () {
    codeInput.value = codeInput.value.toLowerCase().replace(/[^a-f0-9]/g, '').slice(0, 12);
    codeInput.removeAttribute('aria-invalid');
    setStatus(lookupStatus, '', false);
  });

  uploadForm.addEventListener('submit', async function (event) {
    event.preventDefault();
    const formData = new FormData(uploadForm);
    formData.set('expiryTime', expirySelect.value || '2hours');
    const selectedFile = filePicker.file;
    const hasFile = Boolean(selectedFile);
    const hasText = textInput.value.trim().length > 0;

    if (!hasFile && !hasText) {
      setStatus(uploadStatus, '请先输入文字或选择文件。', true);
      textInput.setAttribute('aria-invalid', 'true');
      textInput.focus();
      return;
    }

    filePicker.setAttribute('disabled', '');
    setBusy(uploadSubmitButton, true, '正在生成取件码…', '生成取件码');
    textInput.removeAttribute('aria-invalid');
    setStatus(uploadStatus, '正在生成取件码…', false);
    try {
      const file = selectedFile || new File([textInput.value], '文字.txt');
      const code = await send(file, formData.get('expiryTime'), !selectedFile,
        message => setStatus(uploadStatus, message, false));
      uploadCode.textContent = code;
      const url = new URL('/clipboard/', window.location.origin);
      url.searchParams.set('code', code);
      uploadLink.href = url.href;
      uploadLink.textContent = url.href;
      uploadLink.hidden = true;
      copyLinkButton.textContent = '复制链接';
      copyCodeButton.textContent = '复制取件码';
      uploadQrCode.replaceChildren();
      uploadQrCode.hidden = false;
      setStatus(qrCodeStatus, '', false);
      try {
        new QRCode(uploadQrCode, {
          text: url.href,
          width: 160,
          height: 160,
          colorDark: '#000000',
          colorLight: '#ffffff',
          correctLevel: QRCode.CorrectLevel.M
        });
        // The QR container already has an accessible label.
        uploadQrCode.removeAttribute('title');
      } catch (error) {
        uploadQrCode.hidden = true;
        setStatus(qrCodeStatus, '二维码生成失败，请使用取件码或链接。', true);
      }
      uploadExpiryLabel.textContent = expiryDescription(formData);
      setStatus(uploadStatus, '', false);
      showView('upload-result');
      notify('success', '已生成取件码。');
    } catch (error) {
      setStatus(uploadStatus, error.userMessage || '生成取件码失败，请稍后再试。', true);
      (hasFile ? filePicker : textInput).setAttribute('aria-invalid', 'true');
      (hasFile ? filePicker : textInput).focus();
    } finally {
      filePicker.removeAttribute('disabled');
      setBusy(uploadSubmitButton, false, '正在生成取件码…', '生成取件码');
    }
  });

  copyCodeButton.addEventListener('click', async function () {
    try {
      await navigator.clipboard.writeText(uploadCode.textContent || '');
      const originalText = copyCodeButton.textContent;
      copyCodeButton.textContent = '已复制';
      window.setTimeout(function () { copyCodeButton.textContent = originalText; }, 1600);
      notify('success', '取件码已复制。');
    } catch (error) {
      notify('error', '复制失败，请手动复制。');
    }
  });

  copyLinkButton.addEventListener('click', async function () {
    try {
      await navigator.clipboard.writeText(uploadLink.href);
      copyLinkButton.textContent = '已复制';
      window.setTimeout(function () { copyLinkButton.textContent = '复制链接'; }, 1600);
      notify('success', '取件链接已复制。');
    } catch (error) {
      uploadLink.hidden = false;
      notify('error', '复制失败，请手动复制链接。');
    }
  });

  newTransferButton.addEventListener('click', resetHome);
  lookupBackButton.addEventListener('click', resetHome);

  downloadLink.addEventListener('click', async function () {
    const info = currentLookupInfo;
    if (!info || downloadLink.hasAttribute('disabled')) return;
    if (info.size <= 4000000) {
      window.location.href = info.path;
      return;
    }
    setBusy(downloadLink, true, '下载中 0%', '下载文件');
    try {
      const blob = await download(info, percent => { downloadLink.textContent = '下载中 ' + percent + '%'; });
      const link = document.createElement('a');
      link.href = URL.createObjectURL(blob);
      link.download = info.name;
      link.click();
      setTimeout(() => URL.revokeObjectURL(link.href), 60000);
    } catch {
      notify('error', '下载中断，请重新下载。');
    } finally {
      setBusy(downloadLink, false, '', '下载文件');
    }
  });

  lookupForm.addEventListener('submit', async function (event) {
    event.preventDefault();
    await lookupTransfer();
  });

  async function lookupTransfer() {
    if (lookupSubmitButton.hasAttribute('disabled')) return;
    const code = (codeInput.value || '').toLowerCase().replace(/[^a-f0-9]/g, '').slice(0, 12);
    codeInput.value = code;
    resetLookupResult();

    if (![11, 12].includes(code.length)) {
      setStatus(lookupStatus, '请输入完整的取件码。', true);
      codeInput.setAttribute('aria-invalid', 'true');
      codeInput.focus();
      return;
    }

    setBusy(lookupSubmitButton, true, '正在查找…', '取出');
    codeInput.removeAttribute('aria-invalid');
    setStatus(lookupStatus, '正在查找…', false);
    try {
      const response = await fetch('/api/clipboard/info/' + code);
      if (response.status === 404 || response.status === 410) {
        const message = response.status === 410 ? '这份内容已经过期。' : '没有找到对应内容，请检查取件码。';
        setStatus(lookupStatus, message, true);
        codeInput.setAttribute('aria-invalid', 'true');
        codeInput.focus();
        notify('warning', message);
        return;
      }

      if (!response.ok) throw Error();
      const info = (await response.json()).fileInfo;
      currentLookupInfo = info;
      fileName.textContent = info.name || '-';
      fileSize.textContent = formatFileSize(info.size || 0);
      fileExpiryTime.textContent = formatDate(info.expiryDate);
      downloadLink.dataset.downloadUrl = info.path;
      downloadLink.hidden = false;
      fileInfo.hidden = false;
      setStatus(lookupStatus, '', false);
      showView('lookup-result');

      const mimeType = (info.mimetype || '').toLowerCase();
      if (mimeType.startsWith('text/')) {
        const textResponse = await fetch(downloadLink.dataset.downloadUrl);
        if (textResponse.ok) {
          textPreview.textContent = await textResponse.text();
          textPreview.hidden = false;
          copyTextButton.hidden = false;
        }
      } else if (mimeType.startsWith('image/')) {
        imagePreview.src = downloadLink.dataset.downloadUrl;
        imagePreview.hidden = false;
      }
    } catch (error) {
      setStatus(lookupStatus, '取出失败，请稍后再试。', true);
      codeInput.setAttribute('aria-invalid', 'true');
      showView('home');
      codeInput.focus();
      notify('error', '取出失败，请稍后再试。');
    } finally {
      setBusy(lookupSubmitButton, false, '正在查找…', '取出');
    }
  }

  copyTextButton.addEventListener('click', async function () {
    try {
      await navigator.clipboard.writeText(textPreview.textContent || '');
      notify('success', '文字已复制。');
    } catch (error) {
      notify('error', '复制失败，请手动选择文字。');
    }
  });

  const linkedCode = new URLSearchParams(window.location.search).get('code');
  if (linkedCode !== null) {
    if (/^[a-f0-9]{11,12}$/.test(linkedCode)) {
      codeInput.value = linkedCode;
      lookupTransfer();
    } else {
      setStatus(lookupStatus, '链接中的取件码无效，请输入取件码。', true);
      codeInput.setAttribute('aria-invalid', 'true');
    }
  }
})();
