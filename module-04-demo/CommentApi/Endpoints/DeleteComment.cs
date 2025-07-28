using CommentApi.Domain;

namespace CommentApi.Endpoints;

public static class DeleteComment
{
    public static void MapDeleteCommentEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/comments/{id:int}", async (
            int id,
            ICommentRepository commentRepository
            ) =>
        {
            // Check if comment exists
            var existingComment = await commentRepository.GetByIdAsync(id);
            if (existingComment == null)
            {
                return Results.NotFound();
            }

            // Delete the comment
            await commentRepository.DeleteAsync(id);

            return Results.NoContent();
        });
    }
}