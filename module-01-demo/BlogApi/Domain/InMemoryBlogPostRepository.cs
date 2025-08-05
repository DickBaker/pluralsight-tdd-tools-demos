namespace BlogApi.Domain;

public class InMemoryBlogPostRepository : IBlogPostRepository
{
    readonly List<BlogPost> _posts = [];
    int _nextId = 1;

    public async Task<BlogPost> CreateAsync(BlogPost post)
    {
        post.Id = _nextId++;
        _posts.Add(post);
        return await Task.FromResult(post);
    }

    public async Task<BlogPost?> GetByIdAsync(int id)
    {
        BlogPost? post = _posts.FirstOrDefault(p => p.Id == id);
        return await Task.FromResult(post);
    }
}