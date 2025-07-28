import { useState, useEffect } from 'react';
import type { BlogPost } from '../types';
import { apiService, ApiError } from '../services/api';

export function usePosts() {
  const [posts, setPosts] = useState<BlogPost[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const loadPosts = async () => {
      try {
        setLoading(true);
        setError(null);
        const fetchedPosts = await apiService.getAllPosts();
        setPosts(fetchedPosts);
      } catch (err) {
        const errorMessage = err instanceof ApiError
          ? err.message
          : 'Failed to load blog posts';
        setError(errorMessage);
      } finally {
        setLoading(false);
      }
    };

    loadPosts();
  }, []);

  return { posts, loading, error };
}