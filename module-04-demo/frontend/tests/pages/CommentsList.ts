import { Page, expect } from '@playwright/test';
import { PageObjectBase } from './PageObjectBase';

export class CommentsList extends PageObjectBase {
  constructor(page: Page) {
    super(page);
  }

  // List-level Actions
  async addComment(content: string): Promise<void> {
    await this.page.fill("[data-testid='comment-input']", content);
    await this.page.click("[data-testid='add-comment-button']");
  }

  // List-level State Queries
  async getCommentsCount(): Promise<number> {
    return await this.page.locator("[data-testid^='comment-']").count();
  }

  async hasNoCommentsMessage(): Promise<boolean> {
    return await this.page.locator("[data-testid='no-comments']").isVisible();
  }

  async isLoading(): Promise<boolean> {
    return await this.page.locator("[data-testid='comments-loading']").isVisible();
  }

  async hasError(): Promise<boolean> {
    return await this.page.locator("[data-testid='comments-error']").isVisible();
  }

  async hasComments(): Promise<boolean> {
    const comments = await this.page.locator("[data-testid^='comment-']");
    return await comments.count() > 0;
  }

  // List-level Assertions
  async assertCommentsLoaded(expectedCount: number): Promise<void> {
    await expect(this.page.locator("[data-testid^='comment-']")).toHaveCount(expectedCount);
  }

  async assertSomeCommentsLoaded(): Promise<void> {
    await expect(this.page.locator("[data-testid^='comment-']").first()).toBeVisible();
  }

  async assertNoCommentsMessage(): Promise<void> {
    await expect(this.page.locator("[data-testid='no-comments']")).toContainText("No comments yet");
  }

  async assertCommentsErrorDisplayed(message: string): Promise<void> {
    await expect(this.page.locator("[data-testid='comments-error']")).toBeVisible();
    await expect(this.page.locator("[data-testid='comments-error']")).toContainText(message);
  }

  async assertCommentsSection(): Promise<void> {
    await expect(this.page.locator("[data-testid='comments-section']")).toBeVisible();
  }

  async assertCommentsCount(expectedCount: number): Promise<void> {
    await expect(this.page.locator("[data-testid='comments-count']")).toContainText(expectedCount.toString());
  }
}