import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    // Accept the Abacus AI Agent preview host during local development.
    allowedHosts: true,
  },
});
