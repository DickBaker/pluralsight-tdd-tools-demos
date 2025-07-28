using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using BlogApi.Domain;
using BlogApi.Tests.Domain;
using Shouldly;

namespace BlogApi.Tests.Endpoints;

public class CommentEndpointsTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;

    // Three comments for PostId 1
    private Comment _comment1 = new Comment { PostId = 1, Author = "John Doe", Content = "Excellent article!", CreatedAt = new DateTime(2025, 6, 28) };
    private Comment _comment2 = new Comment { PostId = 1, Author = "Jane Smith", Content = "Very informative, thanks!", CreatedAt = new DateTime(2025, 6, 29) };
    private Comment _comment3 = new Comment { PostId = 1, Author = "Bob Wilson", Content = "I learned a lot from this.", CreatedAt = new DateTime(2025, 6, 30) };

    // Two comments for PostId 2
    private Comment _comment4 = new Comment { PostId = 2, Author = "Alice Johnson", Content = "Different topic but great read.", CreatedAt = new DateTime(2025, 6, 27) };
    private Comment _comment5 = new Comment { PostId = 2, Author = "Charlie Brown", Content = "Looking forward to more posts like this.", CreatedAt = new DateTime(2025, 6, 28) };


    public CommentEndpointsTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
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
    public async Task CreateComment_ShouldReturnnCreatedComment()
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

        var response = await _client.PostAsync("/api/posts/1/comments", content);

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

        var response = await _client.GetAsync("/api/posts/1/comments");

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
}