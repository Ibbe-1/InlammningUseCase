import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// Klienten anropar alltid /api/... relativt sin egen adress. I drift ligger
// den bakom samma Kestrel som API:t, och i utveckling står den på 5173 medan
// API:t står på 5199 – det glappet täcks av proxyn nedan, inte av en
// bas-URL i koden. En adress som skiljer sig mellan miljöer är en adress som
// kommer att vara fel i en av dem.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: 'http://localhost:5199',
        changeOrigin: true,
      },
    },
  },
  build: {
    outDir: 'dist',
    sourcemap: true,
  },
})
