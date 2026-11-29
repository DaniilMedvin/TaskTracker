import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

export default defineConfig({
  plugins: [react()],
  server: {
    // Запросы /api уходят на бэкенд, CORS не нужен
    proxy: {
      '/api': 'http://localhost:5180',
    },
  },
})
