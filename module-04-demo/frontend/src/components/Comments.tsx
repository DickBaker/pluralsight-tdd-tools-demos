import { useComments } from '../hooks';
import { formatDate } from '../utils';

interface CommentsProps {
  postId: number;
}

export default function Comments({ postId }: CommentsProps) {
  const { comments, loading, error, deleteComment } = useComments(postId);

  if (loading) {
    return (
      <div className="comments-loading" data-testid="comments-loading">
        <p>Loading comments...</p>
      </div>
    );
  }

  if (error) {
    return (
      <div className="comments-error" data-testid="comments-error">
        <h4>Error Loading Comments</h4>
        <p>{error}</p>
      </div>
    );
  }

  return (
    <div className="comments-section" data-testid="comments-section">
      <h3>Comments ({comments.length})</h3>

      {comments.length === 0 ? (
        <div className="no-comments" data-testid="no-comments">
          <p>No comments yet. Be the first to comment!</p>
        </div>
      ) : (
        <div className="comments-list" data-testid="comments-list">
          {comments.map((comment) => (
            <article
              key={comment.id}
              className="comment"
              data-testid={`comment-${comment.id}`}
            >
              <div className="comment-header">
                <span className="comment-author" data-testid="comment-author">
                  {comment.author}
                </span>
                <span className="comment-date" data-testid="comment-date">
                  {formatDate(comment.createdAt)}
                </span>
              </div>
              <div className="comment-content" data-testid="comment-content">
                {comment.content}
              </div>
              <span
                className="delete-comment-icon"
                data-testid={`delete-comment-${comment.id}`}
                onClick={() => deleteComment(comment.id)}
                title="Delete comment"
                style={{ cursor: 'pointer', marginLeft: '10px', fontSize: '16px' }}
              >
                🗑️
              </span>
            </article>
          ))}
        </div>
      )}
    </div>
  );
}