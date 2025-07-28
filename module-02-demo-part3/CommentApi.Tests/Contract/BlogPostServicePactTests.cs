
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
    public async Task CheckCommentPermission_WhenPostExists_ShouldReturnTrue()
    {
        // Arrange
        var _postId = 1;
        _pactBuilder
            .UponReceiving("A request for an existing blog post")
            .Given($"Post with ID {_postId} exists")
            .WithRequest(HttpMethod.Get, $"/api/posts/{_postId}")
            .WithHeader("Accept", "application/json")
            .WillRespond()
            .WithStatus(200)
            .WithHeader("Content-Type", "application/json")
            .WithJsonBody(new
            {
                id = _postId,
                title = "Getting Started with TDD",
                body = "Test-Driven Development is a practice that can improve your code quality and design...",
                commentsEnabled = true
            });

        // Act & Assert
        await _pactBuilder.VerifyAsync(async ctx =>
        {
            _httpClient.BaseAddress = ctx.MockServerUri;
            var blogPostService = new HttpBlogPostService(_httpClient);
            var result = await blogPostService.CheckCommentPermission(_postId);
            result.ShouldBe(CommentPermissionResult.Allowed);
        });
    }

    [Fact]
    public async Task CheckCommentPermission_WhenPostDoesNotExist_ShouldReturnPostNotFound()
    {
        // Arrange
        var _postId = 999;
        _pactBuilder
            .UponReceiving("A request for a non-existent blog post")
            .Given($"Post with ID {_postId} does not exist")
            .WithRequest(HttpMethod.Get, $"/api/posts/{_postId}")
            .WithHeader("Accept", "application/json")
            .WillRespond()
            .WithStatus(404);

        // Act & Assert
        await _pactBuilder.VerifyAsync(async ctx =>
        {
            _httpClient.BaseAddress = ctx.MockServerUri;
            var blogPostService = new HttpBlogPostService(_httpClient);
            var result = await blogPostService.CheckCommentPermission(_postId);
            result.ShouldBe(CommentPermissionResult.PostNotFound);
        });
    }

    [Fact]
    public async Task CheckCommentPermission_WhenCommentsEnabled_ShouldReturnAllowed()
    {
        // Arrange
        var _postId = 3;
        _pactBuilder
            .UponReceiving("A request for an existing blog post with comments enabled")
            .Given($"Post with ID {_postId} has comments enabled")
            .WithRequest(HttpMethod.Get, $"/api/posts/{_postId}")
            .WithHeader("Accept", "application/json")
            .WillRespond()
            .WithStatus(200)
            .WithHeader("Content-Type", "application/json")
            .WithJsonBody(new
            {
                id = _postId,
                title = "Building Minimal APIs",
                body = "With .NET 6+, you can build lightweight APIs using the minimal API approach...",
                commentsEnabled = true
            });

        // Act & Assert
        await _pactBuilder.VerifyAsync(async ctx =>
        {
            _httpClient.BaseAddress = ctx.MockServerUri;
            var blogPostService = new HttpBlogPostService(_httpClient);
            var result = await blogPostService.CheckCommentPermission(_postId);
            result.ShouldBe(CommentPermissionResult.Allowed);
        });
    }

    [Fact]
    public async Task CheckCommentPermission_WhenCommentsDisabled_ShouldReturnCommentsDisabled()
    {
        // Arrange
        var _postId = 2;
        _pactBuilder
            .UponReceiving("A request for an existing blog post with comments disabled")
            .Given($"Post with ID {_postId} has comments disabled")
            .WithRequest(HttpMethod.Get, $"/api/posts/{_postId}")
            .WithHeader("Accept", "application/json")
            .WillRespond()
            .WithStatus(200)
            .WithHeader("Content-Type", "application/json")
            .WithJsonBody(new
            {
                id = _postId,
                title = "CQRS Pattern in .NET",
                body = "Command Query Responsibility Segregation (CQRS) is a pattern that separates read and update operations...",
                commentsEnabled = false
            });

        // Act & Assert
        await _pactBuilder.VerifyAsync(async ctx =>
        {
            _httpClient.BaseAddress = ctx.MockServerUri;
            var blogPostService = new HttpBlogPostService(_httpClient);
            var result = await blogPostService.CheckCommentPermission(_postId);
            result.ShouldBe(CommentPermissionResult.CommentsDisabled);
        });
    }
}