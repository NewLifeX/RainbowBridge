/// <reference types="vitest/config" />
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'
import path from 'path'

export default defineConfig({
  plugins: [react(), tailwindcss()],
  resolve: {
    alias: { '@': path.resolve(__dirname, './src') },
  },
  build: {
    outDir: path.resolve(__dirname, '../Rainbow.Web/wwwroot'),
    emptyOutDir: true,
  },
  server: {
    proxy: {
      '/api': { target: 'http://localhost:8080', changeOrigin: false },
      '/admin': { target: 'http://localhost:8080', changeOrigin: false },
      '/Admin': { target: 'http://localhost:8080', changeOrigin: false },
      '/Sso': { target: 'http://localhost:8080', changeOrigin: false },
      '/sso': { target: 'http://localhost:8080', changeOrigin: false },
      '/Sso/': { target: 'http://localhost:8080', changeOrigin: false },
      '/Content': { target: 'http://localhost:8080', changeOrigin: false },
    },
  },
  test: {
    globals: true,
    environment: 'jsdom',
    setupFiles: ['./src/test/setup.ts'],
    css: true,
  },
})