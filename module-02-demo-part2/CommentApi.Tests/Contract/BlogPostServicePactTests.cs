
using System.Reflection.Metadata;
using CommentApi.Services;
using PactNet;
using PactNet.Output.Xunit;
using Shouldly;
using Xunit.Abstractions;

namespace CommentApi.Tests.Contract;

public class BlogPostServicePactTests
{

    private readonly IPactBuilderV4 _pactBuilder;
    private readonly HttpClient _httpClient;

    public BlogPostServicePactTests(ITestOutputHelper output)
    {
        var config = new PactConfig
        {
            PactDir = Path.Combine("..", "..", "..", "pacts"),
            Outputters = [new XunitOutput(output)]
        };

        _pactBuilder = PactNet.Pact.V4("CommentApi", "BlogApi", config).WithHttpInteractions();
        _httpClient = new HttpClient();
    }

    [Fact]
    public async Task GetPost_WhenPostExists_ShouldReturn200()
    {
        // Arrange
        _pactBuilder
            .UponReceiving("A request for an existing blog post")
            .Given("Post with ID 1 exists")
            .WithRequest(HttpMethod.Get, "/api/posts/1")
            .WithHeader("Accept", "application/json")
            .WillRespond()
            .WithStatus(200)
            .WithHeader("Content-Type", "application/json")
            .WithJsonBody(new {
                id = 1,
                title = "Getting Started with TDD",
                body = "Test-Driven Development is a practice that can improve your code quality and design..."
            });

        // Act & Assert
        await _pactBuilder.VerifyAsync(async ctx =>
        {
            _httpClient.BaseAddress = ctx.MockServerUri;
            var blogPostService = new HttpBlogPostService(_httpClient);
            var result = await blogPostService.PostExistsAsync(1);
            result.ShouldBeTrue();
        });
    }

    [Fact]
    public async Task GetPost_WhenPostDoesNotExist_ShouldReturn404()
    {
        // Arrange
        _pactBuilder
            .UponReceiving("A request for a non-existent blog post")
            .Given("Post with ID 999 does not exist")
            .WithRequest(HttpMethod.Get, "/api/posts/999")
            .WithHeader("Accept", "application/json")
            .WillRespond()
            .WithStatus(404);

        // Act & Assert
        await _pactBuilder.VerifyAsync(async ctx =>
        {
            _httpClient.BaseAddress = ctx.MockServerUri;
            var blogPostService = new HttpBlogPostService(_httpClient);
            var result = await blogPostService.PostExistsAsync(999);
            result.ShouldBeFalse();
        });
    }
}