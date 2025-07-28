import { renderHook, waitFor } from '@testing-library/react';
import { vi } from 'vitest';
import { usePosts } from './usePosts';
import type { BlogPost } from '../types';

// Mock the API service
vi.mock('../services/api', async () => {
  const actual = await vi.importActual('../services/api');
  return {
    ...actual,
    apiService: {
      getAllPosts: vi.fn(),
    },
  };
});

const mockApiService = await import('../services/api');

describe('usePosts hook', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('returns posts when API call succeeds', async () => {
    const mockPosts: BlogPost[] = [
      { id: 1, title: 'Test Post', body: 'Test content' }
    ];

    vi.mocked(mockApiService.apiService.getAllPosts).mockResolvedValue(mockPosts);

    const { result } = renderHook(() => usePosts());

    // Initially loading
    expect(result.current.loading).toBe(true);
    expect(result.current.posts).toEqual([]);
    expect(result.current.error).toBe(null);

    // Wait for data to load
    await waitFor(() => {
      expect(result.current.loading).toBe(false);
    });

    expect(result.current.posts).toEqual(mockPosts);
    expect(result.current.error).toBe(null);
  });

  it('handles API errors gracefully', async () => {
    vi.mocked(mockApiService.apiService.getAllPosts).mockRejectedValue(
      new Error('Network error')
    );

    const { result } = renderHook(() => usePosts());

    await waitFor(() => {
      expect(result.current.loading).toBe(false);
    });

    expect(result.current.posts).toEqual([]);
    expect(result.current.error).toBe('Failed to load blog posts');
  });
});