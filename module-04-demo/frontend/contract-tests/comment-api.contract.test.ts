import { describe, it } from 'vitest';
import { PactV4 } from '@pact-foundation/pact';

const provider = new PactV4({
  consumer: 'ReactBlogUI',
  provider: 'CommentAPI'
  // dir will be set by vitest config or default to ./pacts
});

// Test helper function for CommentAPI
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

describe('CommentAPI Contract', () => {
  it('deletes a comment successfully', async () => {
    return provider
      .addInteraction()
      .given('comment with ID 123 exists')
      .uponReceiving('a request to delete comment 123')
      .withRequest('DELETE', '/api/comments/123', (builder) => {
        builder.headers({
          'Accept': 'application/json',
          'Content-Type': 'application/json'
        });
      })
      .willRespondWith(204)
      .executeTest(async (mockService) => {
        // This should not throw an error
        await deleteCommentFromUrl(mockService.url, 123);
      });
  });
});