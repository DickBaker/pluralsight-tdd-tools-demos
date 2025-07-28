using BlogApi.Domain;

namespace BlogApi.Endpoints;

public static class GetAllPosts
{
    public static void MapGetAllPostsEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/posts", async (IBlogPostRepository repository) =>
        {
            var posts = await repository.GetAllAsync();
            return Results.Ok(posts);
        });
    }
}