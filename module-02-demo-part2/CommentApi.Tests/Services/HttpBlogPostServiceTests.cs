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
    public async Task PostExistsAsync_WhenPostExists_ShouldReturnTrue()
    {
        // Arrange
        var postId = 1;
        _mockServer
            .Given(Request.Create().WithPath($"/api/posts/{postId}").UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody("{\"id\": 1, \"title\": \"Test Post\", \"body\": \"Test content\"}"));

        // Act
        var result = await _service.PostExistsAsync(postId);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public async Task PostExistsAsync_WhenPostDoesNotExist_ShouldReturnFalse()
    {
        // Arrange
        var postId = 999;
        _mockServer
            .Given(Request.Create().WithPath($"/api/posts/{postId}").UsingGet())
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.NotFound));

        // Act
        var result = await _service.PostExistsAsync(postId);

        // Assert
        result.ShouldBeFalse();
    }

    public void Dispose()
    {
        _httpClient?.Dispose();
        _mockServer?.Stop();
        _mockServer?.Dispose();
    }
}