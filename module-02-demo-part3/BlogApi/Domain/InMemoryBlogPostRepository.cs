namespace BlogApi.Domain;

public class InMemoryBlogPostRepository : IBlogPostRepository
{
    private readonly List<BlogPost> _posts = [];
    private int _nextId = 1;

    public InMemoryBlogPostRepository()
    {
        // Seed with demo data
        SeedDemoData();
    }

    private void SeedDemoData()
    {
        var posts = new[]
        {
            new BlogPost {
                Id = 1,
                CommentsEnabled = true,
                Title = "Getting Started with TDD",
                Body = "Test-Driven Development is a practice that can improve your code quality and design..." },
            new BlogPost {
                Id = 2,
                CommentsEnabled = false,
                Title = "CQRS Pattern in .NET",
                Body = "Command Query Responsibility Segregation (CQRS) is a pattern that separates read and update operations..." },
            new BlogPost {
                Id = 3,
                CommentsEnabled = true,
                Title = "Building Minimal APIs",
                Body = "With .NET 6+, you can build lightweight APIs using the minimal API approach..." }
        };

        _posts.AddRange(posts);
        _nextId = 4; // Set next ID to 4 since we've used 1, 2, 3
    }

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

    public async Task<IEnumerable<BlogPost>> GetAllAsync()
    {
        return await Task.FromResult(_posts.AsEnumerable());
    }
}