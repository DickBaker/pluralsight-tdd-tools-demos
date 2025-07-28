import { Page, expect } from '@playwright/test';
import { PageObjectBase } from './PageObjectBase';

export class BlogPostContent extends PageObjectBase {
  constructor(page: Page) {
    super(page);
  }

  // Content Queries - Scoped to content area only
  async getTitle(): Promise<string> {
    return await this.page.locator(
      "[data-testid='content-area'] [data-testid='post-title']"
    ).textContent() ?? "";
  }

  async getBody(): Promise<string> {
    return await this.page.locator("[data-testid='content-area'] [data-testid='post-body']").textContent() ?? "";
  }

  // State Queries - Scoped to content area only
  async isLoading(): Promise<boolean> {
    return await this.page.locator("[data-testid='content-area'] [data-testid='post-loading']").isVisible();
  }

  async hasError(): Promise<boolean> {
    return await this.page.locator("[data-testid='content-area'] [data-testid='post-error']").isVisible();
  }

  async isVisible(): Promise<boolean> {
    return await this.page.locator("[data-testid='content-area'] [data-testid='blog-post']").isVisible();
  }

  // Assertions - Scoped to content area only
  async assertPostContentDisplayed(expectedTitle: string): Promise<void> {
    await expect(this.page.locator("[data-testid='content-area'] [data-testid='post-title']")).toContainText(expectedTitle);
  }

  async assertTitleIs(expectedTitle: string): Promise<void> {
    await expect(this.page.locator("[data-testid='content-area'] [data-testid='post-title']")).toHaveText(expectedTitle);
  }

  async assertSomePostIsDisplayed(): Promise<void> {
    await expect(this.page.locator("[data-testid='content-area'] [data-testid='post-title']")).toBeVisible();
  }

  async assertPostBodyContains(expectedText: string): Promise<void> {
    await expect(this.page.locator("[data-testid='content-area'] [data-testid='post-body']")).toContainText(expectedText);
  }

  async assertPostErrorDisplayed(message: string): Promise<void> {
    await expect(this.page.locator("[data-testid='content-area'] [data-testid='post-error']")).toBeVisible();
    await expect(this.page.locator("[data-testid='content-area'] [data-testid='post-error']")).toContainText(message);
  }
}