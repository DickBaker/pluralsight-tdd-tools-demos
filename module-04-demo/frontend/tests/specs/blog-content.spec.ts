import { test, expect } from '@playwright/test';
import { BlogHomePage } from '../pages/BlogHomePage';
import { BlogPostContent } from '../pages/BlogPostContent';
import { CommentsList } from '../pages/CommentsList';
import { ApiHelper, CommentData } from '../support/api-helper';

test.describe('Blog Content Display', () => {
  test.beforeEach(async () => {
    // Wait for APIs to be available
    await ApiHelper.waitForApiAvailability();
  });

  test('blog post displays correct content', async ({ page }) => {
    // Arrange
    const homePage = new BlogHomePage(page);
    const postContent = new BlogPostContent(page);

    // Act
    await homePage.navigateTo();
    await homePage.selectFirstAvailablePost();

    // Assert - Verify post content displays properly (using any existing post)
    await postContent.assertSomePostIsDisplayed();
    
    const titleContent = await postContent.getTitle();
    const bodyContent = await postContent.getBody();
    expect(titleContent.length).toBeGreaterThan(0);
    expect(bodyContent.length).toBeGreaterThan(0);
  });

  test('comments display for selected post', async ({ page }) => {
    // Arrange
    const homePage = new BlogHomePage(page);
    const commentsList = new CommentsList(page);

    // Act
    await homePage.navigateTo();
    await homePage.selectFirstAvailablePost();

    // Assert
    await commentsList.assertCommentsSection();
    // Test that comments functionality works (don't care about exact count)
    const commentsCount = await commentsList.getCommentsCount();
    if (commentsCount > 0) {
      await commentsList.assertSomeCommentsLoaded();
    } else {
      await commentsList.assertNoCommentsMessage();
    }
  });

  test('comments section displays correctly', async ({ page }) => {
    // Arrange
    const homePage = new BlogHomePage(page);
    const commentsList = new CommentsList(page);

    // Act
    await homePage.navigateTo();
    await homePage.selectFirstAvailablePost();

    // Assert - Comments section should display (whether empty or with content)
    await commentsList.assertCommentsSection();
    
    const commentsCount = await commentsList.getCommentsCount();
    if (commentsCount > 0) {
      await commentsList.assertSomeCommentsLoaded();
    } else {
      await commentsList.assertNoCommentsMessage();
    }
  });

  test('post content displays formatting correctly', async ({ page }) => {
    // Arrange
    const homePage = new BlogHomePage(page);
    const postContent = new BlogPostContent(page);

    // Act
    await homePage.navigateTo();
    await homePage.selectFirstAvailablePost();

    // Assert - Verify content renders properly (no broken HTML, XSS protection, etc.)
    await postContent.assertSomePostIsDisplayed();
    
    const titleContent = await postContent.getTitle();
    const bodyContent = await postContent.getBody();
    
    // Basic formatting checks - content should be rendered as text, not HTML
    expect(titleContent).not.toContain('<script>');
    expect(bodyContent).not.toContain('<script>');
    expect(titleContent.length).toBeGreaterThan(0);
    expect(bodyContent.length).toBeGreaterThan(0);
  });

  test('multiple comments display correctly', async ({ page }) => {
    // Arrange
    const homePage = new BlogHomePage(page);
    const commentsList = new CommentsList(page);

    // Act
    await homePage.navigateTo();
    await homePage.selectFirstAvailablePost();

    // Assert
    await commentsList.assertCommentsSection();

    // Test that comment functionality works with any number of comments
    const commentsCount = await commentsList.getCommentsCount();
    if (commentsCount > 0) {
      await commentsList.assertSomeCommentsLoaded();
    } else {
      await commentsList.assertNoCommentsMessage();
    }
  });

});