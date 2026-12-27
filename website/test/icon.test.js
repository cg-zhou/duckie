import test from 'node:test';
import assert from 'node:assert/strict';
import { drawIcon, encodeIcon } from '../src/icon.js';

test('ICO directory stores sizes and payload offsets for all six previews', async () => {
  const sizes = [16, 32, 48, 64, 128, 256];
  const canvases = sizes.map(width => ({
    width,
    toBlob(callback, type) {
      assert.equal(type, 'image/png');
      callback(new Blob([new Uint8Array(width)]));
    }
  }));
  const blob = await encodeIcon(canvases);
  const data = new DataView(await blob.arrayBuffer());
  assert.equal(data.getUint16(2, true), 1);
  assert.equal(data.getUint16(4, true), sizes.length);
  let offset = 6 + 16 * sizes.length;
  sizes.forEach((size, index) => {
    const entry = 6 + 16 * index;
    assert.equal(data.getUint8(entry) || 256, size);
    assert.equal(data.getUint8(entry + 1) || 256, size);
    assert.equal(data.getUint32(entry + 8, true), size);
    assert.equal(data.getUint32(entry + 12, true), offset);
    offset += size;
  });
  assert.equal(blob.size, offset);
  await assert.rejects(encodeIcon([]));
});

test('icon preview preserves aspect ratio and centers padded artwork', t => {
  let rect;
  const context = { drawImage(source, ...args) { rect = args; } };
  globalThis.document = { createElement: () => ({ getContext: () => context }) };
  t.after(() => { delete globalThis.document; });
  drawIcon({ naturalWidth: 200, naturalHeight: 100 }, 48, 25);
  assert.deepEqual(rect, [8, 16, 32, 16]);
});
