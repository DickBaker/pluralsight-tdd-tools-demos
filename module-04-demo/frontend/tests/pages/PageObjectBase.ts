import { Page } from '@playwright/test';

export abstract class PageObjectBase {
  protected page: Page;

  constructor(page: Page) {
    this.page = page;
  }
}