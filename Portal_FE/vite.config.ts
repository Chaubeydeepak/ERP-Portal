import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig, loadEnv } from 'vite'
import { toBackendPath } from './gateway.ts'

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '')

  return {
    plugins: [react(), tailwindcss()],
    server: {
      port: 5173,
      proxy: {
        // every request that starts with /gw is sent on to the backend
        '/gw': {
          target: env.BACKEND_URL || 'https://localhost:7071',
          changeOrigin: true,
          xfwd: true, // tell the backend the real IP address of the browser
          secure: false, // accept the local development certificate
          rewrite: toBackendPath,
        },
      },
    },
  }
})
