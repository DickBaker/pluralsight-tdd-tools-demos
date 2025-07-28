namespace CommentApi.Domain;

public class InMemoryCommentRepository : ICommentRepository
{
    private readonly List<Comment> _comments = [];
    private int _nextId = 1;

    public async Task<Comment> CreateAsync(Comment comment)
    {
        comment.Id = _nextId++;
        _comments.Add(comment);
        return await Task.FromResult(comment);
    }

    public Task DeleteByPostIdAsync(int postId)
    {
        _comments.RemoveAll(c => c.PostId == postId);
        return Task.CompletedTask;
    }

    public async Task<Comment?> GetByIdAsync(int id)
    {
        var comment = _comments.FirstOrDefault(c => c.Id == id);
        return await Task.FromResult(comment);
    }

    public async Task<IEnumerable<Comment>> GetCommentsByPostIdAsync(int postId)
    {
        var comments = _comments.Where(c => c.PostId == postId);
        return await Task.FromResult(comments);
    }

    public Task DeleteAsync(int id)
    {
        _comments.RemoveAll(c => c.Id == id);
        return Task.CompletedTask;
    }
}