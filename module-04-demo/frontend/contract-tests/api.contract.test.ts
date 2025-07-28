import { describe, it, expect } from 'vitest';
import { PactV4, MatchersV3 } from '@pact-foundation/pact';
import type { BlogPost } from '../src/types';

const provider = new PactV4({
  consumer: 'ReactBlogUI',
  provider: 'BlogAPI'
  // dir will be set by vitest config or default to ./pacts
});

// Test helper functions that mirror the actual API service methods
async function getAllPostsFromUrl(baseUrl: string): Promise<BlogPost[]> {
  const response = await fetch(`${baseUrl}/api/posts`, {
    headers: {
      'Accept': 'application/json',
    },
  });

  if (!response.ok) {
    throw new Error(`HTTP ${response.status}: ${response.statusText}`);
  }

  return await response.json();
}

async function deleteCommentFromUrl(baseUrl: string, commentId: number): Promise<void> {
  const response = await fetch(`${baseUrl}/api/comments/${commentId}`, {
    method: 'DELETE',
    headers: {
      'Accept': 'application/json',
      'Content-Type': 'application/json',
    },
  });

  if (!response.ok) {
    throw new Error(`HTTP ${response.status}: ${response.statusText}`);
  }
}

describe('BlogAPI Contract', () => {
  it('gets all blog posts for homepage', async () => {
    return provider
      .addInteraction()
      .given('blog posts exist')
      .uponReceiving('a request for all blog posts')
      .withRequest('GET', '/api/posts', (builder) => {
        builder.headers({ 'Accept': 'application/json' });
      })
      .willRespondWith(200, (builder) => {
        builder.headers({ 'Content-Type': 'application/json' });
        builder.jsonBody(MatchersV3.eachLike({
          id: MatchersV3.integer(1),
          title: MatchersV3.string('Getting Started with TDD'),
          body: MatchersV3.string('Test-Driven Development is a practice that can improve your code quality and design...'),
          commentsEnabled: MatchersV3.boolean(true)
        }));
      })
      .executeTest(async (mockService) => {
        const posts = await getAllPostsFromUrl(mockService.url);

        expect(posts).toBeDefined();
        expect(posts.length).toBeGreaterThan(0);
        expect(posts[0]).toHaveProperty('id');
        expect(posts[0]).toHaveProperty('title');
        expect(posts[0]).toHaveProperty('body');
        expect(posts[0]).toHaveProperty('commentsEnabled');
      });
  });
});