import { defineConfig } from 'vite';

export default defineConfig({
  base: './',
  server: {
    port: 5179,
    strictPort: true,
    host: true
  },
  build: {
    target: 'es2020',
    outDir: 'dist',
    assetsInlineLimit: 4096
  }
});
