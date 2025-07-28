using CommentApi.Domain;

namespace CommentApi.Endpoints;

public static class GetCommentsByPostId
{
    public static void MapGetCommentsByPostIdEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/posts/{postId:int}/comments", async (int postId, ICommentRepository repository) =>
        {
            var comments = await repository.GetCommentsByPostIdAsync(postId);
            return Results.Ok(comments);
        });
    }
}