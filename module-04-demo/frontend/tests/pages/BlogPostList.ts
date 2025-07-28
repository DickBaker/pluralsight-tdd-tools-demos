import { Page, expect } from '@playwright/test';
import { PageObjectBase } from './PageObjectBase';

export class BlogPostList extends PageObjectBase {
  constructor(page: Page) {
    super(page);
  }

  // Post Selection Actions
  async selectPost(title: string): Promise<void> {
    await this.page.click(`[data-testid^='blog-post-'] >> text=${title}`);
  }

  async selectPostById(postId: number): Promise<void> {
    await this.page.click(`[data-testid='blog-post-${postId}']`);
  }

  async selectFirstAvailablePost(): Promise<void> {
    await this.page.locator("[data-testid^='blog-post-']").first().click();
  }

  // State Queries
  async getPostTitles(): Promise<string[]> {
    return await this.page.locator("[data-testid='post-title']").allTextContents();
  }

  async isWelcomeMessageVisible(): Promise<boolean> {
    return await this.page.locator("[data-testid='welcome-message']").isVisible();
  }

  async isLoading(): Promise<boolean> {
    return await this.page.locator("[data-testid='loading']").isVisible();
  }

  async hasError(): Promise<boolean> {
    return await this.page.locator("[data-testid='error']").isVisible();
  }

  // Assertions
  async assertPostsLoaded(expectedCount: number): Promise<void> {
    await expect(this.page.locator("[data-testid^='blog-post-']")).toHaveCount(expectedCount);
  }

  async assertPostListLoaded(): Promise<void> {
    // Ensure at least one post exists
    await expect(this.page.locator("[data-testid^='blog-post-']").first()).toBeVisible();
  }

  async assertPostIsSelected(postId: number): Promise<void> {
    await expect(this.page.locator(`[data-testid='blog-post-${postId}']`)).toHaveClass(/selected/);
  }

  async assertErrorDisplayed(message: string): Promise<void> {
    await expect(this.page.locator("[data-testid='error']")).toBeVisible();
    await expect(this.page.locator("[data-testid='error']")).toContainText(message);
  }
}