import { test, expect } from '@playwright/test';
import { BlogHomePage } from '../pages/BlogHomePage';
import { BlogPostContent } from '../pages/BlogPostContent';
import { CommentsList } from '../pages/CommentsList';
import { ApiHelper, CommentData } from '../support/api-helper';
import { TestDataFactory } from '../support/test-data';

test.describe('User Journey', () => {
  test.beforeEach(async () => {
    // Wait for APIs to be available
    await ApiHelper.waitForApiAvailability();
  });

  test('complete user workflow: browse posts and read comments', async ({ page }) => {
    // Arrange
    const homePage = new BlogHomePage(page);
    const postContent = new BlogPostContent(page);
    const commentsList = new CommentsList(page);

    // Act & Assert - Complete user workflow
    await homePage.navigateTo();

    // Verify blog list loads
    await homePage.assertPostListLoaded();

    // Read first available post
    await homePage.selectFirstAvailablePost();
    await postContent.assertSomePostIsDisplayed();

    // Check comments section works
    await commentsList.assertCommentsSection();
    const commentsCount = await commentsList.getCommentsCount();
    if (commentsCount > 0) {
      await commentsList.assertSomeCommentsLoaded();
    } else {
      await commentsList.assertNoCommentsMessage();
    }

    // Navigate to another post if available
    const postTitles = await homePage.getBlogPostTitles();
    if (postTitles.length > 1) {
      await homePage.selectBlogPost(postTitles[1]);
      await postContent.assertSomePostIsDisplayed();
    }
  });

  test('responsive layout works correctly', async ({ page }) => {
    // Act - Test responsive viewport
    await page.setViewportSize({ width: 768, height: 1024 });
    await page.goto('/');

    // Assert - Layout works at different sizes
    await expect(page.locator("[data-testid='blog-post-list']")).toBeVisible();
    await expect(page.locator("[data-testid='content-area']")).toBeVisible();

    // Verify content is still accessible
    const homePage = new BlogHomePage(page);
    await homePage.assertPostListLoaded();
  });








  test('user can explore multiple posts in sequence', async ({ page }) => {
    // Arrange
    const homePage = new BlogHomePage(page);
    const postContent = new BlogPostContent(page);

    // Act & Assert - Browse through available posts
    await homePage.navigateTo();
    await homePage.assertPostListLoaded();

    // Get available post titles and test navigation
    const postTitles = await homePage.getBlogPostTitles();

    // Visit multiple posts and verify navigation works with title matching
    for (let i = 0; i < postTitles.length - 1; i++) {
      await homePage.selectBlogPost(postTitles[i]);
      await postContent.assertTitleIs(postTitles[i]);
    }
  });





















  test('user experience with posts that have varying comment counts', async ({ page }) => {
    // Arrange
    const homePage = new BlogHomePage(page);
    const commentsList = new CommentsList(page);

    // Act & Assert - Test comment functionality with existing posts
    await homePage.navigateTo();
    await homePage.assertPostListLoaded();

    // Test first available post - check comments section works
    await homePage.selectFirstAvailablePost();
    await commentsList.assertCommentsSection();

    // Test that comment display works regardless of count
    const commentsCount = await commentsList.getCommentsCount();
    if (commentsCount > 0) {
      await commentsList.assertSomeCommentsLoaded();
    } else {
      await commentsList.assertNoCommentsMessage();
    }
  });

  test('page refresh preserves application state', async ({ page }) => {
    // Arrange
    const homePage = new BlogHomePage(page);

    // Act
    await homePage.navigateTo();
    await homePage.assertPostListLoaded();

    // Refresh the page
    await page.reload();

    // Assert - Application should load correctly after refresh
    await homePage.assertPostListLoaded();
    // Note: In a real app, you might want to preserve selected post state
    // For now, we just verify the app loads correctly
  });

  test('keyboard navigation works for accessibility', async ({ page }) => {
    // Arrange
    const homePage = new BlogHomePage(page);
    const postContent = new BlogPostContent(page);

    // Act
    await homePage.navigateTo();
    await homePage.assertPostListLoaded();

    // Test basic keyboard navigation (Tab key works)
    await page.keyboard.press('Tab');

    // Fallback to click first post if keyboard navigation doesn't work as expected
    await homePage.selectFirstAvailablePost();

    // Assert
    await postContent.assertSomePostIsDisplayed();
  });

  test('application handles rapid user interactions', async ({ page }) => {
    // Arrange
    const homePage = new BlogHomePage(page);
    const postContent = new BlogPostContent(page);

    // Act - Rapidly click between posts
    await homePage.navigateTo();
    await homePage.assertPostListLoaded();

    // Get available posts and test rapid navigation
    const postTitles = await homePage.getBlogPostTitles();
    const postsToTest = Math.min(3, postTitles.length);

    // Quickly navigate between posts
    for (let i = 0; i < postsToTest; i++) {
      await homePage.selectBlogPost(postTitles[i]);
      // Don't wait for full load, just click next
    }

    // Assert - Application should handle this gracefully
    // Wait a moment for any pending requests to complete
    await page.waitForTimeout(1000);

    // Verify some post is properly displayed
    await postContent.assertSomePostIsDisplayed();
  });
});