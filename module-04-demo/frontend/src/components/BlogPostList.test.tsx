import { render, screen, fireEvent } from '@testing-library/react';
import { vi } from 'vitest';
import BlogPostList from './BlogPostList';

// Mock the hooks
vi.mock('../hooks', () => ({
  usePosts: vi.fn(),
}));

const mockUsePosts = vi.mocked((await import('../hooks')).usePosts);

describe('BlogPostList component', () => {
  const mockOnPostSelect = vi.fn();

  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('shows loading state', () => {
    mockUsePosts.mockReturnValue({
      posts: [],
      loading: true,
      error: null,
    });

    render(<BlogPostList onPostSelect={mockOnPostSelect} selectedPostId={null} />);

    expect(screen.getByTestId('loading')).toBeTruthy();
    expect(screen.getByText('Loading blog posts...')).toBeTruthy();
  });

  it('renders post list when loaded', () => {
    const mockPosts = [
      { id: 1, title: 'First Post', body: 'First post content' },
      { id: 2, title: 'Second Post', body: 'Second post content' }
    ];

    mockUsePosts.mockReturnValue({
      posts: mockPosts,
      loading: false,
      error: null,
    });

    render(<BlogPostList onPostSelect={mockOnPostSelect} selectedPostId={1} />);

    expect(screen.getByTestId('blog-post-list')).toBeTruthy();
    expect(screen.getByText('First Post')).toBeTruthy();
    expect(screen.getByText('Second Post')).toBeTruthy();

    // Check selected state
    const firstPost = screen.getByTestId('blog-post-1');
    expect(firstPost.className).toContain('selected');
  });

  it('calls onPostSelect when post is clicked', () => {
    const mockPosts = [
      { id: 1, title: 'Test Post', body: 'Test content' }
    ];

    mockUsePosts.mockReturnValue({
      posts: mockPosts,
      loading: false,
      error: null,
    });

    render(<BlogPostList onPostSelect={mockOnPostSelect} selectedPostId={null} />);

    const postItem = screen.getByTestId('blog-post-1');
    fireEvent.click(postItem);

    expect(mockOnPostSelect).toHaveBeenCalledWith(1);
  });
});