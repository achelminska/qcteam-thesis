import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// Podczas pracy (npm run dev) zapytania /api idą do lokalnego API, więc przeglądarka nie widzi CORS.
export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    proxy: {
      '/api': 'http://localhost:5133',
    },
  },
})
