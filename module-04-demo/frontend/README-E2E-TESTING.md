# E2E Testing with Playwright

This document explains how to set up and run the Playwright end-to-end tests for the Blog UI application.

## Overview

The E2E test suite uses Playwright with TypeScript to test the blog application's user interface and interactions with the backend APIs. The tests cover:

- **Blog Navigation**: Selecting and viewing different blog posts
- **Content Display**: Verifying blog posts and comments render correctly
- **Error Handling**: Testing graceful failure when APIs are unavailable
- **User Journeys**: Complete workflows from browsing to reading content

## Prerequisites

Before running the E2E tests, ensure you have:

1. **Node.js** (version 16 or higher)
2. **Backend APIs running**:
   - BlogAPI on `http://localhost:5256`
   - CommentAPI on `http://localhost:5274`
3. **Frontend application** running on `http://localhost:5173`

## Installation

1. **Install Playwright dependencies**:
   ```bash
   cd frontend/blog-ui
   npm install
   ```

2. **Install Playwright browsers** (first time only):
   ```bash
   npm run test:e2e:install
   ```

## Project Structure

```
frontend/blog-ui/
├── tests/
│   ├── pages/                    # Page Object Models
│   │   ├── PageObjectBase.ts     # Base class for all page objects
│   │   ├── BlogHomePage.ts       # Home page with blog list
│   │   ├── BlogPostPage.ts       # Individual blog post view
│   │   ├── CommentsList.ts        # Comments list component
│   │   └── CommentContent.ts      # Individual comment component
│   ├── specs/                    # Test specifications
│   │   ├── blog-navigation.spec.ts     # Navigation tests
│   │   ├── blog-content.spec.ts        # Content display tests
│   │   ├── error-handling.spec.ts      # Error scenario tests
│   │   └── user-journey.spec.ts        # End-to-end workflows
│   └── support/                  # Test utilities
│       ├── fixtures.ts           # Test fixtures and setup
│       ├── api-helper.ts         # API interaction utilities
│       └── test-data.ts          # Test data generation
├── playwright.config.ts          # Playwright configuration
└── package.json                  # Dependencies and scripts
```

## Running Tests

### Prerequisites Setup

1. **Start the Backend APIs**:
   ```bash
   # In separate terminals or background processes
   cd backend
   dotnet run --project BlogApi &     # Runs on port 5256
   dotnet run --project CommentApi &  # Runs on port 5274
   ```

2. **Start the Frontend**:
   ```bash
   cd frontend/blog-ui
   npm run dev  # Runs on port 5173
   ```

### Basic Test Execution

```bash
cd frontend/blog-ui

# Run all E2E tests
npm run test:e2e

# Run tests with UI mode (interactive)
npm run test:e2e:ui

# Run tests in debug mode
npm run test:e2e:debug

# View test report after running
npm run test:e2e:report
```

### Advanced Test Options

```bash
# Run specific test file
npx playwright test blog-navigation

# Run tests in headed mode (see browser)
npx playwright test --headed

# Run tests on specific browser
npx playwright test --project chromium
npx playwright test --project firefox
npx playwright test --project webkit

# Run tests in parallel
npx playwright test --workers 4

# Run tests with specific tag/grep
npx playwright test --grep "navigation"
```

## Test Categories

### 1. Blog Navigation Tests (`blog-navigation.spec.ts`)
Tests the core navigation functionality:
- Loading blog post list
- Selecting individual posts
- Updating UI state on selection
- Handling multiple posts

**Example test**:
```typescript
test('navigate between posts updates content and selection', async ({ page }) => {
  // Creates test data, navigates between posts, verifies selection
});
```

### 2. Blog Content Tests (`blog-content.spec.ts`)
Tests content display and rendering:
- Blog post content display
- Comments loading and display
- Empty states for posts without comments
- Special character handling

**Example test**:
```typescript
test('blog post displays correct content', async ({ page }) => {
  // Verifies post title, body, date, and comment rendering
});
```

### 3. Error Handling Tests (`error-handling.spec.ts`)
Tests graceful failure scenarios:
- Network failures for blog API
- Network failures for comments API
- Malformed API responses
- HTTP error status codes

**Example test**:
```typescript
test('blog list handles network errors gracefully', async ({ page }) => {
  // Simulates API failure and verifies error message display
});
```

### 4. User Journey Tests (`user-journey.spec.ts`)
Tests complete user workflows:
- End-to-end browsing experience
- Mobile responsive behavior
- Multiple post exploration
- State persistence across page refreshes

**Example test**:
```typescript
test('complete user workflow: browse posts and read comments', async ({ page }) => {
  // Simulates real user browsing and reading content
});
```

## Page Object Models

The tests use the Page Object Model pattern for maintainable test code:

### BlogHomePage
- Navigate to the home page
- Select blog posts
- Verify blog list loading
- Check for error states

### BlogPostPage
- Get post title, body, and date
- Verify content display
- Check loading/error states

### CommentsList & CommentContent
- Get comment count and list operations (CommentsList)
- Individual comment actions like delete, edit (CommentContent)
- Verify comment display and state management
- Check empty states and errors

## Test Data Management

### ApiHelper
Provides utilities for managing test data:
- `seedBlogPost(title, body)` - Creates a blog post
- `seedBlogPosts(count)` - Creates multiple posts
- `seedComments(postId, comments)` - Adds comments to a post
- `clearAllData()` - Cleans up test data

### TestDataFactory
Generates realistic test data:
- Sample blog post titles and content
- Comment authors and content
- Variety for testing different scenarios

## Configuration

### Playwright Configuration (`playwright.config.ts`)
- **Base URL**: `http://localhost:5173`
- **Timeouts**: 30s test timeout, 5s expect timeout
- **Browsers**: Chrome, Firefox, Safari, Mobile
- **Screenshots/Videos**: On failure only
- **Web Server**: Automatically starts frontend if not running

### Browser Support
Tests run on multiple browsers:
- **Chromium** (Desktop Chrome)
- **Firefox** (Desktop Firefox) 
- **WebKit** (Desktop Safari)
- **Mobile** (iPhone 13 simulation)

## Debugging Tests

### Interactive Debugging
```bash
# Run with Playwright UI (recommended)
npm run test:e2e:ui

# Debug specific test
npx playwright test blog-navigation --debug
```

### Troubleshooting

1. **Tests fail with "API not available"**:
   - Ensure BlogAPI is running on port 5256
   - Ensure CommentAPI is running on port 5274
   - Check API logs for errors

2. **Tests fail with "Navigation timeout"**:
   - Ensure frontend is running on port 5173
   - Check for build errors in frontend
   - Verify no firewall blocking localhost connections

3. **Tests are flaky**:
   - Check API response times
   - Increase timeouts if needed
   - Ensure proper test data cleanup

4. **Browser installation issues**:
   ```bash
   npx playwright install --force
   ```

## CI/CD Integration

### GitHub Actions Example
```yaml
name: E2E Tests

on: [push, pull_request]

jobs:
  e2e:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      
      - name: Setup Node.js
        uses: actions/setup-node@v4
        with:
          node-version: '18'
          
      - name: Install dependencies
        run: |
          cd frontend/blog-ui
          npm ci
          
      - name: Install Playwright Browsers
        run: |
          cd frontend/blog-ui
          npx playwright install --with-deps
          
      - name: Start Backend APIs
        run: |
          cd backend
          dotnet run --project BlogApi &
          dotnet run --project CommentApi &
        
      - name: Build and Start Frontend
        run: |
          cd frontend/blog-ui
          npm run build
          npm run preview &
          
      - name: Run Playwright Tests
        run: |
          cd frontend/blog-ui
          npx playwright test
          
      - name: Upload Test Results
        uses: actions/upload-artifact@v4
        if: always()
        with:
          name: playwright-report
          path: frontend/blog-ui/playwright-report/
```

## Writing New Tests

### Test Structure
```typescript
import { test, expect } from '@playwright/test';
import { BlogHomePage } from '../pages/BlogHomePage';
import { ApiHelper } from '../support/api-helper';

test.describe('Feature Name', () => {
  test.beforeEach(async () => {
    await ApiHelper.waitForApiAvailability();
  });

  test('should do something', async ({ page }) => {
    // Arrange - Set up test data
    const postId = await ApiHelper.seedBlogPost('Title', 'Content');
    
    // Act - Perform user actions
    const homePage = new BlogHomePage(page);
    await homePage.navigateTo();
    await homePage.selectBlogPostById(postId);
    
    // Assert - Verify expected outcomes
    await homePage.assertPostIsSelected(postId);
  });
});
```

### Best Practices

1. **Use Page Objects**: Keep selectors and actions in page objects
2. **Meaningful Test Data**: Use realistic titles and content
3. **Wait for APIs**: Always check API availability before tests
4. **Clean Test Data**: Each test should start with clean state
5. **Descriptive Test Names**: Clearly describe what the test verifies
6. **Group Related Tests**: Use `test.describe()` for logical grouping

## Performance Considerations

- **Parallel Execution**: Tests run in parallel by default
- **Test Data**: Use minimal data needed for each test
- **Browser Reuse**: Playwright reuses browser contexts efficiently
- **API Calls**: Batch API setup when possible

## Reporting

After running tests, view the HTML report:
```bash
npm run test:e2e:report
```

The report includes:
- Test execution results
- Screenshots on failures
- Video recordings (on failures)
- Performance timings
- Console logs

## Maintenance

Regular maintenance tasks:
1. **Update Playwright**: `npm update @playwright/test`
2. **Update Browsers**: `npm run test:e2e:install`
3. **Review Failing Tests**: Check for app changes affecting selectors
4. **Update Test Data**: Keep sample content realistic
5. **Performance Monitoring**: Track test execution times

## Support

For issues with E2E tests:
1. Check this documentation
2. Review test failure screenshots/videos
3. Verify API availability and response times
4. Check browser console for JavaScript errors
5. Ensure proper test data cleanup