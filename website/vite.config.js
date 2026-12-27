import { renderDirectory, pages } from './src/pages.js';
import { defineConfig } from 'vite';
import { fileURLToPath } from 'node:url';

export default defineConfig({
  plugins: [{
    name: 'duckie-directory',
    transformIndexHtml(html, context) {
      return renderDirectory(html, context.path);
    }
  }],
  build: {
    rollupOptions: {
      input: {
        main: fileURLToPath(new URL('./index.html', import.meta.url)),
        ...Object.fromEntries(pages.map(({ id }) => [id, fileURLToPath(new URL('./' + id + '/index.html', import.meta.url))])),
        notFound: fileURLToPath(new URL('./404.html', import.meta.url))
      }
    }
  }
});
