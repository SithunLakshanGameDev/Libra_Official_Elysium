/// <reference types="vitest/config" />

import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],

  server: {
    port: 5173,
    strictPort: true,
    // Forward Identity API calls to local Identity service during Vite development.
    proxy: {
      '^/api/identity/': {
        target: process.env.IDENTITY_DEV_ORIGIN || 'http://localhost:5101',
        changeOrigin: true,
        secure: false,
        rewrite: (path) => path.replace(/^\/api\/identity\//, '/api/v1/'),
      },
    },
  },

  preview: {
    port: 4173,
    strictPort: true,
  },

  test: {
    environment: 'jsdom',
    globals: true,
    setupFiles: './src/test/setup.ts',
    css: true,
    restoreMocks: true,
  },
});