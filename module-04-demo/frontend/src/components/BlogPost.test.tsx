import { render, screen } from '@testing-library/react';
import { vi } from 'vitest';
import BlogPost from './BlogPost';

// Mock the hooks
vi.mock('../hooks', () => ({
  usePost: vi.fn(),
}));

// Mock the Comments component
vi.mock('./Comments', () => ({
  default: ({ postId }: { postId: number }) => (
    <div data-testid="comments-mock">Comments for post {postId}</div>
  ),
}));

const mockUsePost = vi.mocked((await import('../hooks')).usePost);

describe('BlogPost component', () => {
  it('shows loading state', () => {
    mockUsePost.mockReturnValue({
      post: null,
      loading: true,
      error: null,
    });

    render(<BlogPost postId={1} />);

    expect(screen.getByTestId('post-loading')).toBeTruthy();
    expect(screen.getByText('Loading blog post...')).toBeTruthy();
  });

  it('renders blog post when loaded', () => {
    const mockPost = {
      id: 1,
      title: 'Test Post',
      body: 'This is the post content\nWith multiple paragraphs'
    };

    mockUsePost.mockReturnValue({
      post: mockPost,
      loading: false,
      error: null,
    });

    render(<BlogPost postId={1} />);

    expect(screen.getByTestId('blog-post')).toBeTruthy();
    expect(screen.getByText('Test Post')).toBeTruthy();
    expect(screen.getByText('This is the post content')).toBeTruthy();
    expect(screen.getByText('With multiple paragraphs')).toBeTruthy();
    expect(screen.getByTestId('comments-mock')).toBeTruthy();
  });

  it('shows error state', () => {
    mockUsePost.mockReturnValue({
      post: null,
      loading: false,
      error: 'Failed to load post',
    });

    render(<BlogPost postId={1} />);

    expect(screen.getByTestId('post-error')).toBeTruthy();
    expect(screen.getByText('Error Loading Post')).toBeTruthy();
    expect(screen.getByText('Failed to load post')).toBeTruthy();
  });
});