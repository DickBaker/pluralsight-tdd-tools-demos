namespace CommentApi.Domain;

public interface ICommentRepository
{
    Task<IEnumerable<Comment>> GetCommentsByPostIdAsync(int postId);
    Task<Comment> CreateAsync(Comment comment);
    Task<Comment?> GetByIdAsync(int id);
    Task DeleteByPostIdAsync(int postId);
    Task DeleteAsync(int id);
}
