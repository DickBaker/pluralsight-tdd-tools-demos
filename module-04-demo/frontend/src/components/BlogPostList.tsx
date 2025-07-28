import { usePosts } from '../hooks';

interface BlogPostListProps {
  onPostSelect: (postId: number) => void;
  selectedPostId: number | null;
}

export default function BlogPostList({ onPostSelect, selectedPostId }: BlogPostListProps) {
  const { posts, loading, error } = usePosts();


  if (loading) {
    return (
      <div className="loading" data-testid="loading">
        <p>Loading blog posts...</p>
      </div>
    );
  }

  if (error) {
    return (
      <div className="error" data-testid="error">
        <h2>Error Loading Posts</h2>
        <p>{error}</p>
        <button onClick={() => window.location.reload()}>
          Try Again
        </button>
      </div>
    );
  }

  if (posts.length === 0) {
    return (
      <div className="empty-state" data-testid="empty-state">
        <h2>No Blog Posts Found</h2>
        <p>There are no blog posts available at the moment.</p>
      </div>
    );
  }

  return (
    <div className="blog-post-list" data-testid="blog-post-list">
      <h2>Blog Posts</h2>
      <div className="posts-container" data-testid="posts-container">
        {posts.map((post) => (
          <article
            key={post.id}
            className={`post-item ${selectedPostId === post.id ? 'selected' : ''}`}
            data-testid={`blog-post-${post.id}`}
            onClick={() => onPostSelect(post.id)}
          >
            <h3 className="post-title" data-testid="post-title">
              {post.title}
            </h3>
            <p className="post-excerpt" data-testid="post-excerpt">
              {post.body.length > 80
                ? `${post.body.substring(0, 80)}...`
                : post.body}
            </p>
          </article>
        ))}
      </div>
    </div>
  );
}