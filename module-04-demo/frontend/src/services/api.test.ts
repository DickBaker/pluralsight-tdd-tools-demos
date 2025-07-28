import { vi, beforeEach, describe, it, expect } from 'vitest';
import { apiService } from './api';

// Mock fetch globally
const mockFetch = vi.fn();
(globalThis as any).fetch = mockFetch;

describe('apiService', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  describe('deleteComment', () => {
    it('calls DELETE endpoint with correct comment ID', async () => {
      // Arrange
      mockFetch.mockResolvedValue({
        ok: true,
        status: 204,
        headers: new Headers(),
      });

      // Act
      await apiService.deleteComment(123);

      // Assert
      expect(mockFetch).toHaveBeenCalledWith(
        'http://localhost:5274/api/comments/123',
        {
          method: 'DELETE',
          headers: {
            'Accept': 'application/json',
            'Content-Type': 'application/json',
          },
        }
      );
    });
  });
});