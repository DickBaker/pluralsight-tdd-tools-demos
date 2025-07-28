import { renderHook, waitFor, act } from '@testing-library/react';
import { vi } from 'vitest';
import { useComments } from './useComments';
import type { Comment } from '../types';

// Mock the API service
vi.mock('../services/api', async () => {
  const actual = await vi.importActual('../services/api');
  return {
    ...actual,
    apiService: {
      getComments: vi.fn(),
      deleteComment: vi.fn(),
    },
  };
});

const mockApiService = await import('../services/api');

describe('useComments hook', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('loads comments for a specific post', async () => {
    const mockComments: Comment[] = [
      {
        id: 1,
        postId: 1,
        author: 'John Doe',
        content: 'Great post!',
        createdAt: '2024-01-01T10:00:00Z'
      }
    ];

    vi.mocked(mockApiService.apiService.getComments).mockResolvedValue(mockComments);

    const { result } = renderHook(() => useComments(1));

    expect(result.current.loading).toBe(true);

    await waitFor(() => {
      expect(result.current.loading).toBe(false);
    });

    expect(result.current.comments).toEqual(mockComments);
    expect(result.current.error).toBe(null);
    expect(mockApiService.apiService.getComments).toHaveBeenCalledWith(1);
  });

  it('handles empty comments list', async () => {
    vi.mocked(mockApiService.apiService.getComments).mockResolvedValue([]);

    const { result } = renderHook(() => useComments(1));

    await waitFor(() => {
      expect(result.current.loading).toBe(false);
    });

    expect(result.current.comments).toEqual([]);
    expect(result.current.error).toBe(null);
  });

  it('deletes a comment successfully', async () => {
    const mockComments: Comment[] = [
      { id: 1, postId: 1, author: 'John', content: 'First comment', createdAt: '2024-01-01T10:00:00Z' },
      { id: 2, postId: 1, author: 'Jane', content: 'Second comment', createdAt: '2024-01-01T11:00:00Z' }
    ];

    vi.mocked(mockApiService.apiService.getComments).mockResolvedValue(mockComments);
    vi.mocked(mockApiService.apiService.deleteComment).mockResolvedValue(undefined);

    const { result } = renderHook(() => useComments(1));

    await waitFor(() => expect(result.current.loading).toBe(false));
    expect(result.current.comments).toHaveLength(2);

    // Act - delete first comment
    await act(async () => {
      await result.current.deleteComment(1);
    });

    // Assert - comment removed from UI and count decreased
    expect(result.current.comments).toHaveLength(1); // Count decreased from 2 to 1
    expect(result.current.comments[0].id).toBe(2); // Correct comment remains
    expect(mockApiService.apiService.deleteComment).toHaveBeenCalledWith(1);
  });
});