import { defineConfig } from 'vite';
import { fileURLToPath } from 'node:url';

export default defineConfig({
  build: {
    rollupOptions: {
      input: {
        main: fileURLToPath(new URL('./index.html', import.meta.url)),
        clipboard: fileURLToPath(new URL('./tools/clipboard/index.html', import.meta.url)),
        ip: fileURLToPath(new URL('./tools/ip/index.html', import.meta.url)),
        pixel: fileURLToPath(new URL('./tools/pixel/index.html', import.meta.url)),
        notFound: fileURLToPath(new URL('./404.html', import.meta.url))
      }
    }
  }
});
