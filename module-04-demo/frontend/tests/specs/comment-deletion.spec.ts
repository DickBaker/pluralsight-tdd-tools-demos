import { test, expect } from '@playwright/test';
import { BlogHomePage } from '../pages/BlogHomePage';
import { BlogPostContent } from '../pages/BlogPostContent';
import { CommentsList } from '../pages/CommentsList';
import { CommentContent } from '../pages/CommentContent';
import { ApiHelper } from '../support/api-helper';

test.describe('Comment Deletion', () => {
  test.beforeEach(async () => {
    // Wait for APIs to be available
    await ApiHelper.waitForApiAvailability();
  });

  test('user can delete a comment and verify all requirements', async ({ page }) => {
    // Arrange
    const homePage = new BlogHomePage(page);
    const postContent = new BlogPostContent(page);
    const commentContent = new CommentContent(page);

    // Act & Assert - Navigate to a post with comments
    await homePage.navigateTo();
    await homePage.selectBlogPost("Getting Started with TDD");

    // Get initial comment count and verify comments exist
    const initialCommentCount = await commentContent.getCommentCount();
    expect(initialCommentCount).toBeGreaterThan(0); // Need comments to delete one

    // REQUIREMENT 1: Delete button exists next to each comment
    await commentContent.assertDeleteButtonVisible();

    // REQUIREMENT 2: Comment disappears immediately when delete button clicked
    const commentToDelete = await commentContent.getFirstCommentText();
    await commentContent.clickDeleteButton(0); // Delete first comment
    await commentContent.assertCommentNotVisible(commentToDelete);

    // REQUIREMENT 3: Comment count decreases by 1
    const newCommentCount = await commentContent.getCommentCount();
    expect(newCommentCount).toBe(initialCommentCount - 1);

    // REQUIREMENT 4: Comment stays deleted after page refresh (proves database deletion)
    await page.reload();
    await postContent.assertSomePostIsDisplayed(); // Wait for page to load

    const finalCommentCount = await commentContent.getCommentCount();
    expect(finalCommentCount).toBe(initialCommentCount - 1);

    // Verify the deleted comment is still not visible after refresh
    await commentContent.assertCommentNotVisible(commentToDelete);
  });
});