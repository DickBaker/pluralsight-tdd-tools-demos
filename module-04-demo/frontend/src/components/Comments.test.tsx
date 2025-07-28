import { render, screen } from '@testing-library/react';
import { vi } from 'vitest';
import Comments from './Comments';

// Mock the hooks
vi.mock('../hooks', () => ({
  useComments: vi.fn(),
}));

const mockUseComments = vi.mocked((await import('../hooks')).useComments);

describe('Comments component', () => {
  it('shows loading state', () => {
    mockUseComments.mockReturnValue({
      comments: [],
      loading: true,
      error: null,
      deleteComment: vi.fn(),
    });

    render(<Comments postId={1} />);

    expect(screen.getByTestId('comments-loading')).toBeTruthy();
    expect(screen.getByText('Loading comments...')).toBeTruthy();
  });

  it('renders comments when loaded', () => {
    const mockComments = [
      {
        id: 1,
        postId: 1,
        author: 'John Doe',
        content: 'Great post!',
        createdAt: '2024-01-01T10:00:00Z'
      }
    ];

    mockUseComments.mockReturnValue({
      comments: mockComments,
      loading: false,
      error: null,
      deleteComment: vi.fn(),
    });

    render(<Comments postId={1} />);

    expect(screen.getByTestId('comments-section')).toBeTruthy();
    expect(screen.getByText('Comments (1)')).toBeTruthy();
    expect(screen.getByText('John Doe')).toBeTruthy();
    expect(screen.getByText('Great post!')).toBeTruthy();
  });

  it('shows no comments message when empty', () => {
    mockUseComments.mockReturnValue({
      comments: [],
      loading: false,
      error: null,
      deleteComment: vi.fn(),
    });

    render(<Comments postId={1} />);

    expect(screen.getByTestId('no-comments')).toBeTruthy();
    expect(screen.getByText('No comments yet. Be the first to comment!')).toBeTruthy();
  });

  it('displays correct comment count in header', () => {
    const mockComments = [
      { id: 1, postId: 1, author: 'John', content: 'Comment 1', createdAt: '2024-01-01T10:00:00Z' },
      { id: 2, postId: 1, author: 'Jane', content: 'Comment 2', createdAt: '2024-01-01T11:00:00Z' },
      { id: 3, postId: 1, author: 'Bob', content: 'Comment 3', createdAt: '2024-01-01T12:00:00Z' }
    ];

    mockUseComments.mockReturnValue({
      comments: mockComments,
      loading: false,
      error: null,
      deleteComment: vi.fn(),
    });

    render(<Comments postId={1} />);

    expect(screen.getByText('Comments (3)')).toBeTruthy();
  });
});