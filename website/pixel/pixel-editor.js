(function () {
  'use strict';

  const DEFAULTS = { hue: 0, saturation: 0, brightness: 0, contrast: 0, grayscale: false, scale: 100, rotation: 0, padding: 0, flipHorizontal: false, flipVertical: false };
  const state = Object.assign({}, DEFAULTS);
  const filePicker = document.getElementById('pixel-file-picker');
  const editor = document.getElementById('pixel-editor');
  const canvas = document.getElementById('pixel-preview');
  const emptyPreview = document.getElementById('pixel-preview-empty');
  const status = document.getElementById('pixel-status');
  const exportButtons = Array.from(document.querySelectorAll('[data-export]'));
  const sliders = Array.from(document.querySelectorAll('[data-filter]'));
  let sourceImage = null;
  let originalName = '';
  let renderFrame = 0;
  const filterProbe = document.createElement('canvas').getContext('2d');
  const needsPixelFilterFallback = !filterProbe || !('filter' in filterProbe) ||
    /iP(?:hone|ad|od)/.test(navigator.userAgent) ||
    (navigator.platform === 'MacIntel' && navigator.maxTouchPoints > 1);

  function setStatus(message, isError) {
    status.textContent = message || '';
    status.classList.toggle('error', Boolean(isError));
  }

  function setExportEnabled(enabled) {
    exportButtons.forEach(function (button) { button.toggleAttribute('disabled', !enabled); });
  }

  function filterString() {
    return [
      'hue-rotate(' + state.hue + 'deg)',
      'saturate(' + (100 + state.saturation) + '%)',
      'brightness(' + (100 + state.brightness) + '%)',
      'contrast(' + (100 + state.contrast) + '%)',
      state.grayscale ? 'grayscale(100%)' : 'grayscale(0%)'
    ].join(' ');
  }

  function rotatedSize(width, height) {
    return Math.abs(state.rotation % 180) === 90
      ? { width: height, height: width }
      : { width: width, height: height };
  }

  function hasColorAdjustments() {
    return state.hue !== 0 || state.saturation !== 0 || state.brightness !== 0 || state.contrast !== 0 || state.grayscale;
  }

  function clampColor(value) {
    return Math.max(0, Math.min(255, value));
  }

  function applyPixelFilters(imageData) {
    if (!hasColorAdjustments()) return;
    const data = imageData.data;
    const hue = state.hue * Math.PI / 180;
    const cosine = Math.cos(hue);
    const sine = Math.sin(hue);
    const saturation = (100 + state.saturation) / 100;
    const brightness = (100 + state.brightness) / 100;
    const contrast = (100 + state.contrast) / 100;

    for (let index = 0; index < data.length; index += 4) {
      if (data[index + 3] === 0) continue;
      let red = data[index];
      let green = data[index + 1];
      let blue = data[index + 2];

      if (state.hue !== 0) {
        const nextRed = (.213 + cosine * .787 - sine * .213) * red +
          (.715 - cosine * .715 - sine * .715) * green +
          (.072 - cosine * .072 + sine * .928) * blue;
        const nextGreen = (.213 - cosine * .213 + sine * .143) * red +
          (.715 + cosine * .285 + sine * .140) * green +
          (.072 - cosine * .072 - sine * .283) * blue;
        const nextBlue = (.213 - cosine * .213 - sine * .787) * red +
          (.715 - cosine * .715 + sine * .715) * green +
          (.072 + cosine * .928 + sine * .072) * blue;
        red = nextRed;
        green = nextGreen;
        blue = nextBlue;
      }

      if (state.saturation !== 0) {
        const luminance = .213 * red + .715 * green + .072 * blue;
        red = luminance + saturation * (red - luminance);
        green = luminance + saturation * (green - luminance);
        blue = luminance + saturation * (blue - luminance);
      }

      red *= brightness;
      green *= brightness;
      blue *= brightness;
      red = (red - 128) * contrast + 128;
      green = (green - 128) * contrast + 128;
      blue = (blue - 128) * contrast + 128;

      if (state.grayscale) {
        const gray = .213 * red + .715 * green + .072 * blue;
        red = gray;
        green = gray;
        blue = gray;
      }

      data[index] = clampColor(red);
      data[index + 1] = clampColor(green);
      data[index + 2] = clampColor(blue);
    }
  }

  function createPixelFilteredCanvas(image, width, height) {
    const filteredCanvas = document.createElement('canvas');
    filteredCanvas.width = width;
    filteredCanvas.height = height;
    const filteredContext = filteredCanvas.getContext('2d', { willReadFrequently: true });
    if (!filteredContext) throw new Error('Canvas is unavailable.');
    filteredContext.imageSmoothingEnabled = true;
    filteredContext.imageSmoothingQuality = 'high';
    filteredContext.drawImage(image, 0, 0, width, height);
    const imageData = filteredContext.getImageData(0, 0, width, height);
    applyPixelFilters(imageData);
    filteredContext.putImageData(imageData, 0, 0);
    return filteredCanvas;
  }

  function drawImage(context, image, sourceWidth, sourceHeight, outputWidth, outputHeight, fillWhite) {
    context.save();
    if (fillWhite) {
      context.fillStyle = '#fff';
      context.fillRect(0, 0, outputWidth, outputHeight);
    }
    context.translate(outputWidth / 2, outputHeight / 2);
    context.scale(state.flipHorizontal ? -1 : 1, state.flipVertical ? -1 : 1);
    context.rotate(state.rotation * Math.PI / 180);
    context.imageSmoothingEnabled = true;
    context.imageSmoothingQuality = 'high';
    if (needsPixelFilterFallback && hasColorAdjustments()) {
      const filteredCanvas = createPixelFilteredCanvas(image, sourceWidth, sourceHeight);
      context.drawImage(filteredCanvas, -sourceWidth / 2, -sourceHeight / 2);
    } else {
      context.filter = filterString();
      context.drawImage(image, -sourceWidth / 2, -sourceHeight / 2, sourceWidth, sourceHeight);
    }
    context.restore();
  }

  function renderPreview() {
    renderFrame = 0;
    if (!sourceImage) return;
    const oriented = rotatedSize(sourceImage.naturalWidth, sourceImage.naturalHeight);
    const paddingFactor = 1 + state.padding / 100 * 2;
    const previewBox = canvas.parentElement;
    const maxWidth = previewBox.clientWidth || 260;
    const maxHeight = previewBox.clientHeight || 220;
    const fit = Math.min(maxWidth / (oriented.width * paddingFactor), maxHeight / (oriented.height * paddingFactor), 1);
    const scaledWidth = Math.max(1, Math.round(sourceImage.naturalWidth * fit));
    const scaledHeight = Math.max(1, Math.round(sourceImage.naturalHeight * fit));
    const output = rotatedSize(scaledWidth, scaledHeight);
    canvas.width = Math.max(1, Math.round(output.width * paddingFactor));
    canvas.height = Math.max(1, Math.round(output.height * paddingFactor));
    const context = canvas.getContext('2d');
    context.clearRect(0, 0, canvas.width, canvas.height);
    try {
      drawImage(context, sourceImage, scaledWidth, scaledHeight, canvas.width, canvas.height, false);
    } catch (error) {
      setStatus('预览处理失败，图片尺寸可能过大。', true);
    }
  }

  function requestPreview() {
    if (renderFrame) cancelAnimationFrame(renderFrame);
    renderFrame = requestAnimationFrame(renderPreview);
  }

  function updateControls() {
    sliders.forEach(function (input) {
      input.value = String(state[input.dataset.filter]);
      document.getElementById(input.id + '-value').textContent = input.value;
    });
    const dimensions = document.getElementById('pixel-dimensions');
    if (sourceImage) {
      const w = Math.max(1, Math.round(sourceImage.naturalWidth * state.scale / 100));
      const h = Math.max(1, Math.round(sourceImage.naturalHeight * state.scale / 100));
      const output = rotatedSize(w, h);
      dimensions.textContent = Math.round(output.width * (1 + state.padding / 50)) + ' × ' + Math.round(output.height * (1 + state.padding / 50)) + ' px';
    } else dimensions.textContent = '—';
    document.querySelectorAll('[data-flip]').forEach(function (button) {
      const active = state[button.dataset.flip === 'horizontal' ? 'flipHorizontal' : 'flipVertical'];
      button.classList.toggle('active', active);
      button.setAttribute('aria-pressed', String(active));
    });
    document.getElementById('pixel-grayscale').checked = state.grayscale;
    document.getElementById('pixel-padding').value = state.padding;
    document.getElementById('pixel-padding-value').textContent = state.padding + '%';
    document.querySelectorAll('[data-scale]').forEach(function (button) {
      const active = Number(button.dataset.scale) === state.scale;
      button.classList.toggle('active', active);
      button.setAttribute('aria-pressed', String(active));
    });
  }

  function resetAll() {
    Object.assign(state, DEFAULTS);
    updateControls();
    requestPreview();
    setStatus('已重置全部调整。');
  }

  function clearSource() {
    sourceImage = null;
    editor.hidden = true;
    emptyPreview.hidden = false;
    canvas.hidden = true;
    setExportEnabled(false);
    updateControls();
  }

  filePicker.addEventListener('change', function (event) {
    clearSource();
    filePicker.toggleAttribute('aria-busy', Boolean(event.detail.file));
    setStatus(event.detail.file ? '正在读取图片…' : '');
  });

  filePicker.addEventListener('preview', function (event) {
    const { file, image } = event.detail;
    filePicker.removeAttribute('aria-busy');
    if (!image) {
      clearSource();
      setStatus('无法读取这张图片，请更换文件。', true);
      return;
    }
    sourceImage = image;
    originalName = file.name;
    editor.hidden = false;
    emptyPreview.hidden = true;
    canvas.hidden = false;
    resetAll();
    setStatus('');
    setExportEnabled(true);
  });

  function exportImage(format) {
    if (!sourceImage) {
      setStatus('请先选择图片。', true);
      filePicker.focus();
      return;
    }
    if (format === 'ico') { document.getElementById('ico-dialog').showModal(); return; }
    const config = {
      png: { mime: 'image/png' },
      jpg: { mime: 'image/jpeg', quality: 0.95 },
      webp: { mime: 'image/webp', quality: 0.92 }
    }[format];
    if (!config) return;
    setExportEnabled(false);
    filePicker.setAttribute('disabled', '');
    const exportName = originalName;
    const activeButton = exportButtons.find(function (button) { return button.dataset.export === format; });
    if (activeButton) {
      activeButton.setAttribute('aria-busy', 'true');
      activeButton.textContent = '生成中…';
    }
    setStatus('正在生成 ' + format.toUpperCase() + '…');
    const sourceWidth = Math.max(1, Math.round(sourceImage.naturalWidth * state.scale / 100));
    const sourceHeight = Math.max(1, Math.round(sourceImage.naturalHeight * state.scale / 100));
    const output = rotatedSize(sourceWidth, sourceHeight);
    const exportCanvas = document.createElement('canvas');
    exportCanvas.width = Math.round(output.width * (1 + state.padding / 50));
    exportCanvas.height = Math.round(output.height * (1 + state.padding / 50));
    try {
      drawImage(exportCanvas.getContext('2d'), sourceImage, sourceWidth, sourceHeight, exportCanvas.width, exportCanvas.height, format === 'jpg');
    } catch (error) {
      setStatus('导出失败，图片尺寸可能超出设备处理能力。', true);
      filePicker.removeAttribute('disabled');
      setExportEnabled(Boolean(sourceImage));
      if (activeButton) {
        activeButton.removeAttribute('aria-busy');
        activeButton.textContent = '下载 ' + format.toUpperCase();
        activeButton.focus();
      }
      return;
    }
    exportCanvas.toBlob(function (blob) {
      if (!blob) {
        setStatus('导出失败，请重试。', true);
        filePicker.removeAttribute('disabled');
        setExportEnabled(Boolean(sourceImage));
        if (activeButton) {
          activeButton.removeAttribute('aria-busy');
          activeButton.textContent = '下载 ' + format.toUpperCase();
          activeButton.focus();
        }
        return;
      }
      const url = URL.createObjectURL(blob);
      const anchor = document.createElement('a');
      anchor.href = url;
      anchor.download = (exportName.replace(/\.[^.]+$/, '') || 'image') + '-edited.' + format;
      document.body.appendChild(anchor);
      anchor.click();
      anchor.remove();
      setTimeout(function () { URL.revokeObjectURL(url); }, 1000);
      setStatus('已生成 ' + exportCanvas.width + ' × ' + exportCanvas.height + ' 图片。');
      filePicker.removeAttribute('disabled');
      setExportEnabled(Boolean(sourceImage));
      if (activeButton) {
        activeButton.removeAttribute('aria-busy');
        activeButton.textContent = '下载 ' + format.toUpperCase();
      }
    }, config.mime, config.quality);
  }

  document.addEventListener('paste', function (event) {
    if (event.defaultPrevented || filePicker.disabled) return;
    if (event.target instanceof Element && event.target.closest('input, textarea, [contenteditable]')) return;
    const file = Array.from(event.clipboardData?.items || [])
      .filter(function (item) { return item.kind === 'file'; })
      .map(function (item) { return item.getAsFile(); })
      .find(function (item) { return item && item.type.startsWith('image/'); });
    if (file && filePicker.loadFile(file)) event.preventDefault();
  });

  sliders.forEach(function (input) {
    input.addEventListener('input', function () {
      state[input.dataset.filter] = Number(input.value);
      document.getElementById(input.id + '-value').textContent = input.value;
      requestPreview();
    });
  });
  document.getElementById('pixel-grayscale').addEventListener('change', function (event) {
    state.grayscale = event.target.checked;
    requestPreview();
  });
  document.querySelectorAll('[data-scale]').forEach(function (button) {
    button.addEventListener('click', function () {
      state.scale = Number(button.dataset.scale);
      updateControls();
      setStatus('导出尺寸设为原图的 ' + state.scale + '%。');
    });
  });
  document.querySelectorAll('[data-rotate]').forEach(function (button) {
    button.addEventListener('click', function () {
      state.rotation = (state.rotation + Number(button.dataset.rotate) + 360) % 360;
      updateControls();
      requestPreview();
    });
  });
  document.querySelectorAll('[data-flip]').forEach(function (button) {
    button.addEventListener('click', function () {
      const key = button.dataset.flip === 'horizontal' ? 'flipHorizontal' : 'flipVertical';
      state[key] = !state[key];
      updateControls();
      requestPreview();
    });
  });
  document.getElementById('pixel-padding').addEventListener('input', function (event) {
    state.padding = Number(event.target.value);
    updateControls();
    requestPreview();
  });
  document.getElementById('ico-download').addEventListener('click', async function () {
    const sizes = Array.from(document.querySelectorAll('#ico-dialog input:checked'), input => Number(input.value));
    const message = document.getElementById('ico-status');
    if (!sizes.length) { message.textContent = '请至少选择一个尺寸。'; return; }
    if (!sourceImage) { message.textContent = '请先选择图片。'; return; }
    const iconName = originalName;
    filePicker.setAttribute('disabled', '');
    const button = this; button.disabled = true; message.textContent = '正在生成…';
    try {
      const width = Math.max(1, Math.round(sourceImage.naturalWidth * state.scale / 100));
      const height = Math.max(1, Math.round(sourceImage.naturalHeight * state.scale / 100));
      const oriented = rotatedSize(width, height);
      const edited = document.createElement('canvas');
      edited.width = Math.round(oriented.width * (1 + state.padding / 50));
      edited.height = Math.round(oriented.height * (1 + state.padding / 50));
      drawImage(edited.getContext('2d'), sourceImage, width, height, edited.width, edited.height, false);
      const images = [];
      for (const size of sizes) {
        const c = document.createElement('canvas'); c.width = c.height = size;
        const scale = Math.min(size / edited.width, size / edited.height);
        const w = edited.width * scale, h = edited.height * scale;
        c.getContext('2d').drawImage(edited, (size-w)/2, (size-h)/2, w, h);
        const blob = await new Promise(resolve => c.toBlob(resolve, 'image/png'));
        if (!blob) throw new Error('PNG conversion failed');
        images.push({ size, bytes: new Uint8Array(await blob.arrayBuffer()) });
      }
      const header = new DataView(new ArrayBuffer(6 + 16 * images.length));
      header.setUint16(2, 1, true); header.setUint16(4, images.length, true);
      let offset = header.byteLength;
      images.forEach((image, index) => { const p = 6 + index * 16; header.setUint8(p, image.size === 256 ? 0 : image.size); header.setUint8(p+1, image.size === 256 ? 0 : image.size); header.setUint16(p+4, 1, true); header.setUint16(p+6, 32, true); header.setUint32(p+8, image.bytes.length, true); header.setUint32(p+12, offset, true); offset += image.bytes.length; });
      const url = URL.createObjectURL(new Blob([header.buffer, ...images.map(i => i.bytes)], {type:'image/x-icon'}));
      const a = document.createElement('a'); a.href = url; a.download = (iconName.replace(/\.[^.]+$/, '') || 'icon') + '.ico'; a.click(); setTimeout(() => URL.revokeObjectURL(url), 1000);
      document.getElementById('ico-dialog').close(); message.textContent = ''; setStatus('ICO 已生成。');
    } catch (error) { message.textContent = '生成失败，请尝试较小的图片。'; }
    finally { button.disabled = false; filePicker.removeAttribute('disabled'); }
  });
  document.getElementById('pixel-reset').addEventListener('click', resetAll);
  exportButtons.forEach(function (button) {
    button.addEventListener('click', function () { exportImage(button.dataset.export); });
  });
  window.addEventListener('resize', requestPreview);
  updateControls();
})();
