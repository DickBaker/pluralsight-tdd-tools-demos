# Blog UI - React TypeScript Frontend

A modern React TypeScript application for the TDD Techniques and Tools course, demonstrating a responsive blog interface with comprehensive E2E testing using Playwright.

## Architecture

- **React 18** with TypeScript for type safety
- **Vite** for fast development and building
- **CSS Modules** for component styling
- **Comprehensive E2E Testing** with Playwright
- **API Integration** with BlogAPI and CommentAPI

## Prerequisites

- **Node.js** 18+ and npm
- **Backend APIs** running:
  - BlogAPI on `http://localhost:5256`
  - CommentAPI on `http://localhost:5274`
- **For WSL users**: See [WSL Setup](#wsl-setup) section below

## Quick Start

### 1. Install Dependencies
```bash
npm install
```

### 2. Start Development Server
```bash
npm run dev
```
The application will be available at `http://localhost:5173`

### 3. Build for Production
```bash
npm run build
```

### 4. Preview Production Build
```bash
npm run preview
```

## Available Scripts

| Script | Description |
|--------|-------------|
| `npm run dev` | Start development server with hot reload |
| `npm run build` | Build for production |
| `npm run preview` | Preview production build locally |
| `npm run lint` | Run ESLint for code quality |
| `npm run test:e2e` | Run all Playwright E2E tests |
| `npm run test:e2e:ui` | Run Playwright tests in interactive UI mode |
| `npm run test:e2e:debug` | Run Playwright tests in debug mode |
| `npm run test:e2e:report` | View detailed test reports |
| `npm run test:e2e:install` | Install Playwright browser dependencies |

## Running Playwright E2E Tests

### Prerequisites for E2E Testing

1. **Install Playwright browsers** (first time only):
   ```bash
   npm run test:e2e:install
   ```
   
   **For WSL users**: You may need to install system dependencies:
   ```bash
   sudo apt update
   sudo apt install -y libnss3-dev libatk-bridge2.0-dev libdrm2 libxkbcommon0 libxcomposite1 libxdamage1 libxrandr2 libgbm1 libxss1 libasound2
   ```

2. **Start backend services**:
   ```bash
   # Terminal 1: BlogAPI
   cd ../../backend
   dotnet run --project BlogApi --urls "http://localhost:5256"
   
   # Terminal 2: CommentAPI  
   cd ../../backend
   dotnet run --project CommentApi --urls "http://localhost:5274"
   ```

3. **Start frontend** (if not using webServer config):
   ```bash
   npm run dev
   ```

### Running Tests

#### Basic Test Execution
```bash
# Run all E2E tests
npm run test:e2e

# Run tests in headless mode (default)
npm run test:e2e -- --headed

# Run specific test file
npm run test:e2e -- tests/specs/blog-navigation.spec.ts

# Run tests matching a pattern
npm run test:e2e -- --grep "navigation"
```

#### Interactive Testing
```bash
# Open Playwright UI for interactive testing
npm run test:e2e:ui

# Debug mode with browser DevTools
npm run test:e2e:debug
```

#### Cross-Browser Testing
```bash
# Run on specific browser
npm run test:e2e -- --project=chromium
npm run test:e2e -- --project=firefox  
npm run test:e2e -- --project=webkit
```

#### Test Reports
```bash
# Generate and view HTML report
npm run test:e2e:report
```

### Test Categories

The E2E test suite is organized into three categories:

1. **Navigation Tests** (`blog-navigation.spec.ts`)
   - Post selection and navigation
   - UI state management
   - Welcome message display

2. **Content Tests** (`blog-content.spec.ts`)  
   - Blog post content rendering
   - Comment display functionality
   - Empty state handling

3. **User Journey Tests** (`user-journey.spec.ts`)
   - Complete user workflows
   - Responsive design
   - End-to-end functionality

### Test Configuration

The Playwright configuration (`playwright.config.ts`) includes:

- **Multi-browser support**: Chrome, Firefox, Safari
- **Automatic screenshots** on test failures  
- **Video recording** for failed tests
- **Trace collection** for debugging
- **Auto-start web server** for tests
- **Parallel execution** for faster feedback

### Troubleshooting E2E Tests

#### Common Issues

1. **Browser installation errors**:
   ```bash
   # Install system dependencies (Linux/WSL)
   sudo npx playwright install-deps
   
   # Or manually install required packages for WSL:
   sudo apt update
   sudo apt install -y libnss3-dev libatk-bridge2.0-dev libdrm2 libxkbcommon0 libxcomposite1 libxdamage1 libxrandr2 libgbm1 libxss1 libasound2
   
   # Reinstall browsers
   npm run test:e2e:install
   ```

2. **Backend APIs not running**:
   ```bash
   # Check if APIs are accessible
   curl http://localhost:5256/api/posts
   curl http://localhost:5274/api/comments
   ```

3. **Port conflicts**:
   - Ensure ports 5173, 5256, 5274 are available
   - Check `playwright.config.ts` for webServer configuration

4. **Test timeouts**:
   - Tests include automatic retry logic
   - API availability is checked before test execution
   - Increase timeout in config if needed

#### Debug Information

```bash
# Run with debug output
DEBUG=pw:api npm run test:e2e

# Verbose test output
npm run test:e2e -- --reporter=line

# Save test artifacts
npm run test:e2e -- --output-dir=test-results
```

## Project Structure

```
frontend/blog-ui/
├── src/
│   ├── components/          # React components
│   │   ├── BlogPost.tsx     # Individual post display
│   │   ├── BlogPostList.tsx # Post sidebar navigation
│   │   └── Comments.tsx     # Comments section
│   ├── services/
│   │   └── api.ts          # API integration layer
│   ├── types/
│   │   └── index.ts        # TypeScript interfaces
│   └── App.tsx             # Main application component
├── tests/                  # Playwright E2E tests
│   ├── pages/              # Page Object Models
│   ├── specs/              # Test specifications
│   └── support/            # Test utilities and fixtures
├── playwright.config.ts    # Playwright configuration
└── package.json           # Dependencies and scripts
```

## API Integration

The frontend integrates with two backend services:

- **BlogAPI** (`localhost:5256`): Blog post management
- **CommentAPI** (`localhost:5274`): Comment management

The `services/api.ts` module provides:
- Type-safe API calls with proper error handling
- Automatic JSON parsing and serialization
- Custom error types for different failure scenarios
- Consistent interface for all API operations

## Development Guidelines

### Component Development
- Use TypeScript for all components
- Include `data-testid` attributes for E2E testing
- Handle loading and error states gracefully
- Follow React best practices for state management

### Testing Best Practices
- Write E2E tests for critical user journeys
- Use Page Object Models for maintainable tests
- Include proper wait conditions for dynamic content
- Test error scenarios and edge cases

### API Integration
- Handle network failures gracefully
- Provide meaningful error messages to users
- Use loading states for better user experience
- Implement proper TypeScript types for API responses

## Production Deployment

### Build Optimization
```bash
# Create optimized production build
npm run build

# Analyze bundle size
npm run build -- --mode=analyze
```

### Environment Configuration
- Update API URLs for production environment
- Configure proper CORS settings on backend
- Set up proper error monitoring and logging

## WSL Setup

### WSL-Specific Configuration

When running in WSL (Windows Subsystem for Linux), you may encounter additional setup requirements for Playwright:

#### 1. System Dependencies
WSL may be missing some graphics libraries required for browser automation:

```bash
# Update package list
sudo apt update

# Install required system dependencies
sudo apt install -y \
  libnss3-dev \
  libatk-bridge2.0-dev \
  libdrm2 \
  libxkbcommon0 \
  libxcomposite1 \
  libxdamage1 \
  libxrandr2 \
  libgbm1 \
  libxss1 \
  libasound2 \
  fonts-liberation \
  libappindicator3-1 \
  xdg-utils
```

#### 2. Display Configuration
If you need to run tests in headed mode (with visible browser), you may need to configure X11 forwarding:

```bash
# Install X11 apps (if not already installed)
sudo apt install x11-apps

# Set DISPLAY variable
export DISPLAY=:0

# Test X11 forwarding
xeyes
```

For WSL2, you might need to use Windows X Server like VcXsrv or X410.

#### 3. Alternative: Use Headless Mode
The safest approach in WSL is to run tests in headless mode (default):

```bash
# Run tests in headless mode (no visible browser)
npm run test:e2e

# Force headless mode explicitly
npm run test:e2e -- --headed=false
```

#### 4. Performance Optimization
WSL file system performance can be improved by working within the WSL filesystem:

```bash
# Ensure you're working in WSL filesystem (not /mnt/c/)
pwd
# Should show something like /home/username/... not /mnt/c/...

# If you're in Windows filesystem, copy project to WSL:
cp -r /mnt/c/path/to/project ~/projects/
```

#### 5. Common WSL Issues

**Permission Issues:**
```bash
# Fix npm permissions
sudo chown -R $(whoami) ~/.npm
sudo chown -R $(whoami) ~/.cache
```

**Port Access:**
```bash
# Ensure Windows Firewall allows WSL ports
# Or access via localhost from Windows: http://localhost:5173
```

**Browser Crashes:**
```bash
# Increase shared memory if browsers crash
sudo mount -o remount,size=2G /dev/shm
```

### Testing WSL Setup

Verify your setup works:

```bash
# 1. Install dependencies
npm install

# 2. Install Playwright browsers
npm run test:e2e:install

# 3. Run a simple test to verify setup
npm run test:e2e -- --grep "navigation" --headed=false

# 4. If successful, run full suite
npm run test:e2e
```

### WSL vs Native Linux

The setup is nearly identical to native Linux, but WSL may require:
- Additional system dependencies installation
- Careful attention to filesystem location (WSL vs Windows)
- Headless mode for browser testing
- Potential X11 configuration for headed testing

For comprehensive E2E testing documentation, see [README-E2E-TESTING.md](./README-E2E-TESTING.md).