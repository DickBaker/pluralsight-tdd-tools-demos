import { Page, expect } from '@playwright/test';
import { PageObjectBase } from './PageObjectBase';

export class CommentContent extends PageObjectBase {
  constructor(page: Page) {
    super(page);
  }

  // Comment count queries
  async getCommentCount(): Promise<number> {
    const headerText = await this.page.locator("[data-testid='comments-section'] h3").textContent() ?? "Comments (0)";
    const match = headerText.match(/\((\d+)\)/);
    return match ? parseInt(match[1], 10) : 0;
  }

  // Comment text queries
  async getFirstCommentText(): Promise<string> {
    return await this.page.locator("[data-testid^='comment-'] [data-testid='comment-content']").first().textContent() ?? "";
  }

  // Delete actions
  async clickDeleteButton(index: number): Promise<void> {
    await this.page.locator("[data-testid^='delete-comment-']").nth(index).click();
  }

  // Delete assertions
  async assertDeleteButtonVisible(): Promise<void> {
    await expect(this.page.locator("[data-testid^='delete-comment-']").first()).toBeVisible();
  }

  async assertCommentNotVisible(commentText: string): Promise<void> {
    await expect(this.page.locator(`[data-testid='comment-content'] >> text=${commentText}`)).not.toBeVisible();
  }
}