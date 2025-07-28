using BlogApi.Domain;

namespace BlogApi.Endpoints;

public static class CreatePost
{
    public static void MapCreatePostEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/posts", async (CreatePostRequest request, IBlogPostRepository repository) =>
        {
            var post = new BlogPost
            {
                Title = request.Title,
                Body = request.Body
            };

            var createdPost = await repository.CreateAsync(post);

            return Results.Created($"/api/posts/{createdPost.Id}", createdPost);
        });
    }
}

public record CreatePostRequest(string Title, string Body);