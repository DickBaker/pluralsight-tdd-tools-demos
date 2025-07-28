using System.Net;
using System.Text;
using System.Text.Json;
using CommentApi.Domain;
using CommentApi.Services;
using Moq;
using Shouldly;

namespace CommentApi.Tests.Endpoints;

public class CommentEndpointsTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;

    // Three comments for PostId 123
    private Comment _comment1 = new Comment { PostId = 123, Author = "John Doe", Content = "Excellent article!", CreatedAt = new DateTime(2025, 6, 28) };
    private Comment _comment2 = new Comment { PostId = 123, Author = "Jane Smith", Content = "Very informative, thanks!", CreatedAt = new DateTime(2025, 6, 29) };
    private Comment _comment3 = new Comment { PostId = 123, Author = "Bob Wilson", Content = "I learned a lot from this.", CreatedAt = new DateTime(2025, 6, 30) };

    // Two comments for PostId 456
    private Comment _comment4 = new Comment { PostId = 456, Author = "Alice Johnson", Content = "Different topic but great read.", CreatedAt = new DateTime(2025, 6, 27) };
    private Comment _comment5 = new Comment { PostId = 456, Author = "Charlie Brown", Content = "Looking forward to more posts like this.", CreatedAt = new DateTime(2025, 6, 28) };


    public CommentEndpointsTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        // Configure mock to return appropriate enum values for different scenarios
        _factory.BlogPostServiceMock.Setup(x => x.CheckCommentPermission(123)).ReturnsAsync(CommentPermissionResult.Allowed);
        _factory.BlogPostServiceMock.Setup(x => x.CheckCommentPermission(456)).ReturnsAsync(CommentPermissionResult.Allowed);
        _factory.BlogPostServiceMock.Setup(x => x.CheckCommentPermission(789)).ReturnsAsync(CommentPermissionResult.CommentsDisabled);
        _factory.BlogPostServiceMock.Setup(x => x.CheckCommentPermission(999)).ReturnsAsync(CommentPermissionResult.PostNotFound);
    }

    private async Task SeedRepositoryWithTestComments(ICommentRepository repository)
    {
        await repository.CreateAsync(_comment1);
        await repository.CreateAsync(_comment2);
        await repository.CreateAsync(_comment3);
        await repository.CreateAsync(_comment4);
        await repository.CreateAsync(_comment5);
    }

    [Fact]
    public async Task CreateComment_ShouldREtuenCreatedComment()
    {
        var commentData = new
        {
            Author = "Andy Watt",
            Content = "Great blog post - really enjoyed it!",
            CreatedAt = new DateTime(2025, 6, 29)
        };

        var content = new StringContent(
            JsonSerializer.Serialize(commentData, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        var response = await _client.PostAsync("/api/posts/123/comments", content);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var responseBody = await response.Content.ReadAsStreamAsync();
        var comment = JsonSerializer.Deserialize<Comment>(responseBody, _jsonOptions);

        comment.ShouldNotBeNull();

        comment.Author.ShouldBe("Andy Watt");
    }

    [Fact]
    public async Task GetByPostId_ReturnsAllCommentsForPost()
    {
        await SeedRepositoryWithTestComments(_factory.CommentRepository);

        var response = await _client.GetAsync("/api/posts/123/comments");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CreateComment_WithNonExistentPostId_ShouldReturn404()
    {
        // Given there is no blog post with id 999
        var commentData = new
        {
            Author = "Test Author",
            Content = "Test comment content",
            CreatedAt = new DateTime(2025, 6, 29)
        };

        var content = new StringContent(
            JsonSerializer.Serialize(commentData, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        // When I send a POST request to "/api/posts/999/comments" with the comment data
        var response = await _client.PostAsync("/api/posts/999/comments", content);

        // Then the response status code should be 404
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);

        // And the comment should not be stored in the database
        var comments = await _factory.CommentRepository.GetCommentsByPostIdAsync(999);
        comments.ShouldBeEmpty();
    }

    [Fact]
    public async Task CreateComment_WithCommentsDisabled_ShouldReturn403()
    {
        // Given there is a blog post with id 789 that has comments disabled
        var commentData = new
        {
            Author = "Test Author",
            Content = "Test comment content",
            CreatedAt = new DateTime(2025, 6, 29)
        };

        var content = new StringContent(
            JsonSerializer.Serialize(commentData, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        // When I send a POST request to "/api/posts/789/comments" with the comment data
        var response = await _client.PostAsync("/api/posts/789/comments", content);

        // Then the response status code should be 403
        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);

        // And the comment should not be stored in the database
        var comments = await _factory.CommentRepository.GetCommentsByPostIdAsync(789);
        comments.ShouldBeEmpty();
    }



    [Fact]
    public async Task DeleteComment_WithValidId_ShouldReturnNoContent()
    {
        // Arrange - Seed repository with test comments
        await SeedRepositoryWithTestComments(_factory.CommentRepository);

        // Get the first comment ID for testing
        var comments = await _factory.CommentRepository.GetCommentsByPostIdAsync(123);
        var firstComment = comments.First();
        var commentId = firstComment.Id;

        // Act - Delete the comment
        var response = await _client.DeleteAsync($"/api/comments/{commentId}");

        // Assert - Should return 204 No Content
        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        // And the comment should be deleted from the repository
        var deletedComment = await _factory.CommentRepository.GetByIdAsync(commentId);
        deletedComment.ShouldBeNull();
    }
}