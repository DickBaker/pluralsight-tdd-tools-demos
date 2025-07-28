import { test as baseTest, expect } from '@playwright/test';
import { ApiHelper } from './api-helper';

// Test fixture to manage API state and cleanup
export const test = baseTest.extend({
  // Global setup/teardown happens in playwright.config.ts
  page: async ({ page }, use) => {
    // Clean API state before each test
    await ApiHelper.clearAllData();

    // Make page available to test
    await use(page);

    // Cleanup after test
    await ApiHelper.clearAllData();
  },
});

export { expect };