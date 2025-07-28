namespace CommentApi.Services;

public interface IBlogPostService
{
    Task<bool> PostExistsAsync(int postId);
}