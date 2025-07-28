import { Page, expect } from '@playwright/test';
import { PageObjectBase } from './PageObjectBase';
import { BlogPostList } from './BlogPostList';
import { BlogPostContent } from './BlogPostContent';
import { CommentsList } from './CommentsList';
import { CommentContent } from './CommentContent';

export class BlogHomePage extends PageObjectBase {
  // Component objects
  public readonly postList: BlogPostList;
  public readonly postContent: BlogPostContent;
  public readonly commentsList: CommentsList;
  public readonly commentContent: CommentContent;

  constructor(page: Page) {
    super(page);
    this.postList = new BlogPostList(page);
    this.postContent = new BlogPostContent(page);
    this.commentsList = new CommentsList(page);
    this.commentContent = new CommentContent(page);
  }

  // Navigation
  async navigateTo(): Promise<void> {
    await this.page.goto('/');
  }

  async selectBlogPost(title: string): Promise<void> {
    await this.postList.selectPost(title);
  }

  async getBlogPostTitles(): Promise<string[]> {
    return await this.postList.getPostTitles();
  }

  async assertPostListLoaded(): Promise<void> {
    await this.postList.assertPostListLoaded();
  }

  async selectFirstAvailablePost(): Promise<void> {
    await this.postList.selectFirstAvailablePost();
  }

  async assertBlogPostsLoaded(expectedCount: number): Promise<void> {
    await this.postList.assertPostsLoaded(expectedCount);
  }

  async assertPostIsSelected(postId: number): Promise<void> {
    await this.postList.assertPostIsSelected(postId);
  }

  // Page-level state queries
  async isWelcomeMessageVisible(): Promise<boolean> {
    return await this.postList.isWelcomeMessageVisible();
  }

  async isLoading(): Promise<boolean> {
    return await this.postList.isLoading();
  }

  async hasError(): Promise<boolean> {
    return await this.postList.hasError();
  }

  async assertErrorDisplayed(message: string): Promise<void> {
    await this.postList.assertErrorDisplayed(message);
  }
}