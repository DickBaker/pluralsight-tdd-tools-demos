export interface CommentData {
  author: string;
  content: string;
}

export class ApiHelper {
  private static readonly BLOG_API_BASE = 'http://localhost:5256/api';
  private static readonly COMMENT_API_BASE = 'http://localhost:5274/api';

  static async seedBlogPost(title: string, body: string): Promise<number> {
    try {
      const response = await fetch(`${this.BLOG_API_BASE}/posts`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ title, body })
      });
      
      if (!response.ok) {
        throw new Error(`Failed to create blog post: ${response.status}`);
      }
      
      const post = await response.json();
      return post.id;
    } catch (error) {
      console.error('Failed to seed blog post:', error);
      throw error;
    }
  }

  static async seedBlogPosts(count: number): Promise<number[]> {
    const postIds: number[] = [];
    for (let i = 1; i <= count; i++) {
      const id = await this.seedBlogPost(`Test Post ${i}`, `Content for post ${i}. This is a longer content to test the display of blog posts in the UI.`);
      postIds.push(id);
    }
    return postIds;
  }

  static async seedComments(postId: number, comments: CommentData[]): Promise<void> {
    for (const comment of comments) {
      try {
        const response = await fetch(`${this.COMMENT_API_BASE}/posts/${postId}/comments`, {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({
            postId,
            author: comment.author,
            content: comment.content
          })
        });
        
        if (!response.ok) {
          throw new Error(`Failed to create comment: ${response.status}`);
        }
      } catch (error) {
        console.error('Failed to seed comment:', error);
        throw error;
      }
    }
  }

  static async clearAllData(): Promise<void> {
    try {
      console.log('Attempting to clear test data...');
      
      // The current APIs don't have DELETE endpoints for clearing data
      // Since they use in-memory databases, data persists between test runs
      // We need to implement individual item deletion for now
      
      // Get all posts and delete them individually
      const postsResponse = await fetch(`${this.BLOG_API_BASE}/posts`);
      if (postsResponse.ok) {
        const posts = await postsResponse.json();
        console.log(`Found ${posts.length} posts to potentially clear`);
        
        // Note: Individual DELETE endpoints don't exist either
        // For now, just log what we would clean up
        if (posts.length > 3) {
          console.warn(`Warning: ${posts.length} posts exist, but no DELETE endpoints available for cleanup`);
        }
      }
      
      // Since we can't actually clear data, this method is essentially a no-op
      // The real solution is to add DELETE endpoints to the APIs
      console.log('Data clearing skipped - no DELETE endpoints available');
    } catch (error) {
      console.warn('Failed to clear test data:', error);
      // Don't throw - this is cleanup, and some failures are acceptable
    }
  }

  static async waitForApiAvailability(): Promise<void> {
    const maxRetries = 30;
    const retryDelay = 1000; // 1 second

    for (let i = 0; i < maxRetries; i++) {
      try {
        const [blogResponse, commentResponse] = await Promise.all([
          fetch(`${this.BLOG_API_BASE}/posts`),
          fetch(`${this.COMMENT_API_BASE}/posts/1/comments`)
        ]);

        if (blogResponse.ok || commentResponse.status === 404) {
          // APIs are responding (404 is fine for comments endpoint)
          return;
        }
      } catch (error) {
        console.log(`Waiting for APIs... (${i + 1}/${maxRetries})`);
      }

      await new Promise(resolve => setTimeout(resolve, retryDelay));
    }

    throw new Error('APIs are not available after waiting');
  }

  // Note: These methods would need actual implementation based on your deployment strategy
  static async stopBlogApi(): Promise<void> {
    throw new Error('stopBlogApi not implemented - depends on deployment strategy');
  }

  static async startBlogApi(): Promise<void> {
    throw new Error('startBlogApi not implemented - depends on deployment strategy');
  }

  static async stopCommentApi(): Promise<void> {
    throw new Error('stopCommentApi not implemented - depends on deployment strategy');
  }

  static async startCommentApi(): Promise<void> {
    throw new Error('startCommentApi not implemented - depends on deployment strategy');
  }
}