export function drawIcon(source, size, padding = 0) {
  const canvas = document.createElement('canvas');
  canvas.width = canvas.height = size;
  const width = source.naturalWidth || source.width;
  const height = source.naturalHeight || source.height;
  const scale = size / (Math.max(width, height) * (1 + padding / 50));
  const w = width * scale;
  const h = height * scale;
  const context = canvas.getContext('2d');
  context.imageSmoothingQuality = 'high';
  context.drawImage(source, (size - w) / 2, (size - h) / 2, w, h);
  return canvas;
}

export async function encodeIcon(canvases) {
  if (!canvases.length) throw new Error('No icon sizes selected');
  const header = new DataView(new ArrayBuffer(6 + 16 * canvases.length));
  header.setUint16(2, 1, true);
  header.setUint16(4, canvases.length, true);
  let offset = header.byteLength;
  const images = [];
  for (const canvas of canvases) {
    const png = await new Promise(resolve => canvas.toBlob(resolve, 'image/png'));
    if (!png) throw new Error('PNG conversion failed');
    const entry = 6 + 16 * images.length;
    // ICO uses zero for 256 pixels.
    const size = canvas.width === 256 ? 0 : canvas.width;
    header.setUint8(entry, size);
    header.setUint8(entry + 1, size);
    header.setUint16(entry + 4, 1, true);
    header.setUint16(entry + 6, 32, true);
    header.setUint32(entry + 8, png.size, true);
    header.setUint32(entry + 12, offset, true);
    offset += png.size;
    images.push(png);
  }
  return new Blob([header.buffer, ...images], { type: 'image/x-icon' });
}

export async function downloadIcon(canvases, name) {
  const url = URL.createObjectURL(await encodeIcon(canvases));
  const link = document.createElement('a');
  link.href = url;
  link.download = (name.replace(/\.[^.]+$/, '') || 'icon') + '.ico';
  link.click();
  setTimeout(() => URL.revokeObjectURL(url), 1000);
}
