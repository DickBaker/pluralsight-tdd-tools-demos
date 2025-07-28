import { defineConfig, devices } from '@playwright/test';

export default defineConfig({
  testDir: './tests/specs',
  timeout: 60000, // Longer timeout for Docker startup
  expect: {
    timeout: 10000 // Longer expect timeout for Docker
  },
  use: {
    baseURL: 'http://localhost:3000', // Docker compose UI port
    screenshot: 'on',
    video: 'retain-on-failure',
    trace: 'on-failure'
  },
  projects: [
    {
      name: 'chromium',
      use: { ...devices['Desktop Chrome'] }
    }
  ],
  // No webServer - Docker Compose handles this
});