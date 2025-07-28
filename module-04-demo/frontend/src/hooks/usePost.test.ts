import { renderHook, waitFor } from '@testing-library/react';
import { vi } from 'vitest';
import { usePost } from './usePost';
import type { BlogPost } from '../types';

// Mock the API service
vi.mock('../services/api', async () => {
  const actual = await vi.importActual('../services/api');
  return {
    ...actual,
    apiService: {
      getPost: vi.fn(),
    },
  };
});

const mockApiService = await import('../services/api');

describe('usePost hook', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('loads a specific post by ID', async () => {
    const mockPost: BlogPost = {
      id: 1,
      title: 'Test Post',
      body: 'This is a test post content'
    };

    vi.mocked(mockApiService.apiService.getPost).mockResolvedValue(mockPost);

    const { result } = renderHook(() => usePost(1));

    expect(result.current.loading).toBe(true);
    expect(result.current.post).toBe(null);

    await waitFor(() => {
      expect(result.current.loading).toBe(false);
    });

    expect(result.current.post).toEqual(mockPost);
    expect(result.current.error).toBe(null);
    expect(mockApiService.apiService.getPost).toHaveBeenCalledWith(1);
  });

  it('handles post not found', async () => {
    vi.mocked(mockApiService.apiService.getPost).mockRejectedValue(
      new Error('Post not found')
    );

    const { result } = renderHook(() => usePost(999));

    await waitFor(() => {
      expect(result.current.loading).toBe(false);
    });

    expect(result.current.post).toBe(null);
    expect(result.current.error).toBe('Failed to load blog post');
  });
});