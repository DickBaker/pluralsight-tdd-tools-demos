using BlogApi.Domain;

namespace BlogApi.Endpoints;

public static class GetCommnetsByPostId
{
    public static void MapGetCommnetsByPostIdEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/posts/{postId:int}/comments", async (int postId, ICommentRepository repository) =>
        {
            var comments = await repository.GetCommentsByPostIdAsync(postId);
            return Results.Ok(comments);
        });
    }
}