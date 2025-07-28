import { usePost } from '../hooks';
import Comments from './Comments';

interface BlogPostProps {
  postId: number;
}

export default function BlogPost({ postId }: BlogPostProps) {
  const { post, loading, error } = usePost(postId);


  if (loading) {
    return (
      <div className="post-loading" data-testid="post-loading">
        <p>Loading blog post...</p>
      </div>
    );
  }

  if (error) {
    return (
      <div className="post-error" data-testid="post-error">
        <h2>Error Loading Post</h2>
        <p>{error}</p>
        <button onClick={() => window.location.reload()}>
          Try Again
        </button>
      </div>
    );
  }

  if (!post) {
    return (
      <div className="post-not-found" data-testid="post-not-found">
        <h2>Post Not Found</h2>
        <p>The blog post you're looking for doesn't exist.</p>
      </div>
    );
  }

  return (
    <div className="blog-post" data-testid="blog-post">

      <article className="post-content" data-testid="post-content">
        <header className="post-header">
          <h1 className="post-title" data-testid="post-title">
            {post.title}
          </h1>
        </header>

        <div className="post-body" data-testid="post-body">
          {post.body.split('\n').map((paragraph, index) => (
            <p key={index}>{paragraph}</p>
          ))}
        </div>
      </article>

      <Comments postId={postId} />
    </div>
  );
}