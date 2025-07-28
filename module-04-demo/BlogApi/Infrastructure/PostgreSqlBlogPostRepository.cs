using BlogApi.Domain;
using Microsoft.EntityFrameworkCore;

namespace BlogApi.Infrastructure;

public class PostgreSqlBlogPostRepository : IBlogPostRepository
{
    private readonly BlogDbContext _context;

    public PostgreSqlBlogPostRepository(BlogDbContext context)
    {
        _context = context;
    }

    public async Task<BlogPost> CreateAsync(BlogPost blogPost)
    {
        _context.BlogPosts.Add(blogPost);
        await _context.SaveChangesAsync();
        return blogPost;
    }

    public async Task<IEnumerable<BlogPost>> GetAllAsync()
    {
        return await _context.BlogPosts.ToListAsync();
    }

    public async Task<BlogPost?> GetByIdAsync(int id)
    {
        return await _context.BlogPosts.FirstOrDefaultAsync(p => p.Id == id);
    }
}