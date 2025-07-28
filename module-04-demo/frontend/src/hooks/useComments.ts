import { useState, useEffect } from 'react';
import type { Comment } from '../types';
import { apiService, ApiError } from '../services/api';

export function useComments(postId: number) {
  const [comments, setComments] = useState<Comment[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const loadComments = async () => {
      try {
        setLoading(true);
        setError(null);
        const fetchedComments = await apiService.getComments(postId);
        setComments(fetchedComments);
      } catch (err) {
        const errorMessage = err instanceof ApiError
          ? err.message
          : 'Failed to load comments';
        setError(errorMessage);
      } finally {
        setLoading(false);
      }
    };

    loadComments();
  }, [postId]);

  const deleteComment = async (commentId: number) => {
    try {
      // Optimistic update - remove comment from UI immediately
      setComments(prevComments => prevComments.filter(comment => comment.id !== commentId));

      // Make API call to delete comment from server
      await apiService.deleteComment(commentId);
    } catch (err) {
      // Rollback on error - reload comments
      const errorMessage = err instanceof ApiError
        ? err.message
        : 'Failed to delete comment';
      setError(errorMessage);

      // Reload comments to restore state
      try {
        const fetchedComments = await apiService.getComments(postId);
        setComments(fetchedComments);
      } catch {
        // If reload fails, keep the error state
      }
    }
  };

  return { comments, loading, error, deleteComment };
}