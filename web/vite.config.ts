import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true,
    // The browser talks to one address; Vite passes /api requests to the .NET app.
    proxy: { '/api': 'http://localhost:5041' },
  },
})
