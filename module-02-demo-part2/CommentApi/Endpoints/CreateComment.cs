using CommentApi.Domain;
using CommentApi.Services;

namespace CommentApi.Endpoints;

public static class CreateComment
{
    public static void MapCreateCommentEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/posts/{postId:int}/comments", async (
            int postId,
            CreateCommentRequest request,
            ICommentRepository commentRepository,
            IBlogPostService blogPostService
            ) =>
        {
            // Check if the blog post exists
            var postExists = await blogPostService.PostExistsAsync(postId);
            if (!postExists)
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