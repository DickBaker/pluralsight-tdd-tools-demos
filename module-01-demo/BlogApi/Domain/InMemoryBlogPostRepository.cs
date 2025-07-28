namespace BlogApi.Domain;

public class InMemoryBlogPostRepository : IBlogPostRepository
{
    private readonly List<BlogPost> _posts = new();
    private int _nextId = 1;

    public async Task<BlogPost> CreateAsync(BlogPost post)
    {
        post.Id = _nextId++;
        _posts.Add(post);
        return await Task.FromResult(post);
    }

    public async Task<BlogPost?> GetByIdAsync(int id)
    {
        var post = _posts.FirstOrDefault(p => p.Id == id);
        return await Task.FromResult(post);
    }
}