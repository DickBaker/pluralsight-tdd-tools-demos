using BlogApi.Domain;

namespace BlogApi.Endpoints;

public static class CreateComment_ShouldREtuenCreatedComment
{
    public static void MapCreateCommentEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/posts/{postId:int}/comments", async (
            int postId, CreateCommentRequest request,
            ICommentRepository commentRepository,
            IBlogPostRepository blogPostRepository) =>
        {
            // Check if the blog post exists
            var post = await blogPostRepository.GetByIdAsync(postId);
            if (post == null)
            {
                return Results.NotFound();
            }

            var comment = new Comment
            {
                Author = request.Author,
                Content = request.Content,
                PostId = postId,
            };

            var createdComment = await commentRepository.CreateAsync(comment);
            return Results.Created($"/api/posts/{postId}/comments/{createdComment.Id}", createdComment);
        });
    }
}

public record CreateCommentRequest(string Author, string Content, DateTime CreatedAt);