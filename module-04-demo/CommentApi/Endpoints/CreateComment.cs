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
            // Check comment permissions
            var permission = await blogPostService.CheckCommentPermission(postId);
            return permission switch
            {
                CommentPermissionResult.PostNotFound => Results.NotFound(),
                CommentPermissionResult.CommentsDisabled => Results.Problem("Comments are disabled for this post", statusCode: 403),
                CommentPermissionResult.Allowed => await CreateCommentAsync(),
                _ => Results.NotFound()
            };

            async Task<IResult> CreateCommentAsync()
            {
                var comment = new Comment
                {
                    Author = request.Author,
                    Content = request.Content,
                    PostId = postId,
                };

                var createdComment = await commentRepository.CreateAsync(comment);
                return Results.Created($"/api/posts/{postId}/comments/{createdComment.Id}", createdComment);
            }
        });
    }
}

public record CreateCommentRequest(string Author, string Content, DateTime CreatedAt);