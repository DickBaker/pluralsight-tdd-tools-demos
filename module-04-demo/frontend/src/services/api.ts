import type { BlogPost, Comment } from '../types';

const BLOG_API_BASE = import.meta.env.VITE_BLOG_API_BASE || 'http://localhost:5256/api';
const COMMENT_API_BASE = import.meta.env.VITE_COMMENT_API_BASE || 'http://localhost:5274/api';

class ApiService {
  private async fetchWithErrorHandling<T>(url: string, options?: RequestInit): Promise<T> {
    try {
      const response = await fetch(url, {
        headers: {
          'Accept': 'application/json',
          'Content-Type': 'application/json',
          ...options?.headers,
        },
        ...options,
      });

      if (!response.ok) {
        throw new ApiError(`HTTP ${response.status}: ${response.statusText}`, response.status);
      }

      // Handle empty responses (like DELETE 204 No Content)
      const contentType = response.headers.get('content-type');
      if (!contentType || !contentType.includes('application/json')) {
        return {} as T;
      }

      return await response.json();
    } catch (error) {
      if (error instanceof ApiError) {
        throw error;
      }
      throw new ApiError('Network error occurred');
    }
  }

  async getAllPosts(): Promise<BlogPost[]> {
    return this.fetchWithErrorHandling<BlogPost[]>(`${BLOG_API_BASE}/posts`);
  }

  async getPost(id: number): Promise<BlogPost> {
    return this.fetchWithErrorHandling<BlogPost>(`${BLOG_API_BASE}/posts/${id}`);
  }

  async getComments(postId: number): Promise<Comment[]> {
    return this.fetchWithErrorHandling<Comment[]>(`${COMMENT_API_BASE}/posts/${postId}/comments`);
  }

  async deleteComment(commentId: number): Promise<void> {
    return this.fetchWithErrorHandling<void>(
      `${COMMENT_API_BASE}/comments/${commentId}`,
    {
      method: 'DELETE',
    });
  }
}

export class ApiError extends Error {
  public status?: number;

  constructor(message: string, status?: number) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
  }
}

export const apiService = new ApiService();