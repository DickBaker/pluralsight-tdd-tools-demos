namespace BlogApi.Domain;

public interface IBlogPostRepository
{
    Task<BlogPost> CreateAsync(BlogPost post);
    Task<BlogPost?> GetByIdAsync(int id);
    Task<IEnumerable<BlogPost>> GetAllAsync();
}

// internal class InMemoryBlogPostRepository
// {
//     internal Task<BlogPost> CreateAsync(BlogPost post)
//     {
//         throw new NotImplementedException();
//     }

//     internal Task<BlogPost> GetByIdAsync(int value)
//     {
//         throw new NotImplementedException();
//     }
// }
