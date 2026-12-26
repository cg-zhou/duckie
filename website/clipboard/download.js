// Bound each edge request so a slow transfer can resume at a chunk boundary.
export async function download(info, progress) {
  const chunk = 4000000;
  const count = Math.ceil(info.size / chunk);
  const parts = [];
  let next = 0;
  let received = 0;
  const controller = new AbortController();
  async function worker() {
    while (next < count && !controller.signal.aborted) {
      const index = next++;
      const expected = Math.min(chunk, info.size - index * chunk);
      for (let attempt = 0; ; attempt++) {
        try {
          const response = await fetch(info.path + '?part=' + index, { signal: controller.signal });
          if (!response.ok) throw Error('Download failed');
          const data = await response.blob();
          if (data.size !== expected) throw Error('Incomplete download');
          parts[index] = data;
          received += data.size;
          progress(Math.floor(received / info.size * 100));
          break;
        } catch (error) {
          if (attempt >= 2 || controller.signal.aborted) throw error;
        }
      }
    }
  }
  try {
    await Promise.all(Array.from({ length: Math.min(5, count) }, worker));
    return new Blob(parts, { type: 'application/octet-stream' });
  } finally {
    controller.abort();
  }
}
