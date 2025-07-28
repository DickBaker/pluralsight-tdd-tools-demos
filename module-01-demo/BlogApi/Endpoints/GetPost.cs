using BlogApi.Domain;

namespace BlogApi.Endpoints;

public static class GetPost
{
    public static void MapGetPostEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/posts/{id:int}", async (int id, IBlogPostRepository repository) =>
        {
            var post = await repository.GetByIdAsync(id);
            //return Results.Ok(post);
            return post == null ? Results.NotFound() : Results.Ok(post);
        });
    }
}