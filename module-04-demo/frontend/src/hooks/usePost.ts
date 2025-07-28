import { useState, useEffect } from 'react';
import type { BlogPost } from '../types';
import { apiService, ApiError } from '../services/api';

export function usePost(postId: number) {
  const [post, setPost] = useState<BlogPost | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const loadPost = async () => {
      try {
        setLoading(true);
        setError(null);
        const fetchedPost = await apiService.getPost(postId);
        setPost(fetchedPost);
      } catch (err) {
        const errorMessage = err instanceof ApiError
          ? err.message
          : 'Failed to load blog post';
        setError(errorMessage);
      } finally {
        setLoading(false);
      }
    };

    loadPost();
  }, [postId]);

  return { post, loading, error };
}