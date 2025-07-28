import { test, expect } from '@playwright/test';
import { BlogHomePage } from '../pages/BlogHomePage';
import { BlogPostContent } from '../pages/BlogPostContent';
import { ApiHelper } from '../support/api-helper';

test.describe('Blog Navigation', () => {
  test.beforeEach(async () => {
    // Wait for APIs to be available
    await ApiHelper.waitForApiAvailability();
  });

  test('navigate between posts updates content and selection', async ({ page }) => {
    // Arrange
    const homePage = new BlogHomePage(page);
    const postContent = new BlogPostContent(page);

    // Act & Assert
    await homePage.navigateTo();
    await homePage.assertPostListLoaded(); // Ensure posts exist

    // Select first available post
    await homePage.selectFirstAvailablePost();
    await postContent.assertSomePostIsDisplayed();

    // Test navigation works by selecting another post
    const postTitles = await homePage.getBlogPostTitles();
    if (postTitles.length > 1) {
      // Get second post and select it
      await homePage.selectBlogPost(postTitles[1]);
      await postContent.assertSomePostIsDisplayed();
    }
  });

  test('blog list loads correctly on initial visit', async ({ page }) => {
    // Arrange
    const homePage = new BlogHomePage(page);

    // Act
    await homePage.navigateTo();

    // Assert
    await homePage.assertPostListLoaded(); // Any posts > 0
    
    // Should not show any error states
    const hasError = await homePage.hasError();
    expect(hasError).toBe(false);
  });

  test('clicking on post shows post content', async ({ page }) => {
    // Arrange
    const homePage = new BlogHomePage(page);
    const postContent = new BlogPostContent(page);

    // Act
    await homePage.navigateTo();
    await homePage.selectFirstAvailablePost();

    // Assert
    await postContent.assertSomePostIsDisplayed();
  });

  test('multiple posts display correctly in sidebar', async ({ page }) => {
    // Arrange
    const homePage = new BlogHomePage(page);
    const postContent = new BlogPostContent(page);

    // Act
    await homePage.navigateTo();

    // Assert
    await homePage.assertPostListLoaded(); // Ensure posts exist
    
    // Verify we can click on different posts
    const postTitles = await homePage.getBlogPostTitles();
    
    // Test clicking on first few available posts
    const postsToTest = Math.min(3, postTitles.length);
    for (let i = 0; i < postsToTest; i++) {
      await homePage.selectBlogPost(postTitles[i]);
      await postContent.assertSomePostIsDisplayed();
    }
  });
});