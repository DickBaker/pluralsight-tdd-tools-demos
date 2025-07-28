using System.Net;
using CommentApi.Services;
using Shouldly;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace CommentApi.Tests.Services;

public class HttpBlogPostServiceTests : IDisposable
{
    private readonly WireMockServer _mockServer;
    private readonly HttpClient _httpClient;
    private readonly HttpBlogPostService _service;

    public HttpBlogPostServiceTests()
    {
        _mockServer = WireMockServer.Start();
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(_mockServer.Url!)
        };
        _service = new HttpBlogPostService(_httpClient);
    }

    [Fact]
    public async Task CheckCommentPermission_WhenPostExists_ShouldReturnAllowed()
    {
        // Arrange
        var postId = 1;
        _mockServer
            .Given(Request.Create().WithPath($"/api/posts/{postId}").UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody("{\"id\": 1, \"title\": \"Test Post\", \"body\": \"Test content\", \"commentsEnabled\": true}"));

        // Act
        var result = await _service.CheckCommentPermission(postId);

        // Assert
        result.ShouldBe(CommentPermissionResult.Allowed);
    }

    [Fact]
    public async Task CheckCommentPermission_WhenPostDoesNotExist_ShouldReturnPostNotFound()
    {
        // Arrange
        var postId = 999;
        _mockServer
            .Given(Request.Create().WithPath($"/api/posts/{postId}").UsingGet())
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.NotFound));

        // Act
        var result = await _service.CheckCommentPermission(postId);

        // Assert
        result.ShouldBe(CommentPermissionResult.PostNotFound);
    }

    [Fact]
    public async Task CheckCommentPermission_WhenCommentsAreDisabled_ShouldReturnCommentsDisabled()
    {
        // Arrange
        var postId = 1;
        _mockServer
            .Given(Request.Create().WithPath($"/api/posts/{postId}").UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody("{\"id\": 1, \"title\": \"Test Post\", \"body\": \"Test content\", \"commentsEnabled\": false}"));

        // Act
        var result = await _service.CheckCommentPermission(postId);

        // Assert
        result.ShouldBe(CommentPermissionResult.CommentsDisabled);
    }

    public void Dispose()
    {
        _httpClient?.Dispose();
        _mockServer?.Stop();
        _mockServer?.Dispose();
    }
}