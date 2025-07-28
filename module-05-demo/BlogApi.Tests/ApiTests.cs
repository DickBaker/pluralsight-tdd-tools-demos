using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Text;
using System.Text.Json;

namespace BlogApi.Tests;

public class ApiTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public ApiTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task Api_Should_Start_Successfully()
    {
        // This test just verifies the API can start and Swagger endpoint is accessible
        var response = await _client.GetAsync("/swagger/index.html");

        Assert.True(response.IsSuccessStatusCode);
    }

    [Fact]
    public async Task POST_Blogs_Should_Return_201_Created_With_Blog_ID()
    {
        // Arrange
        var blogData = new
        {
            Title = "Test Blog Post",
            Body = "This is a test blog post content"
        };
        var json = JsonSerializer.Serialize(blogData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/blogs", content);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var blogResponse = JsonSerializer.Deserialize<JsonElement>(responseContent);

        Assert.True(blogResponse.TryGetProperty("id", out var idProperty));
        Assert.True(idProperty.GetInt32() > 0);
    }

    [Fact]
    public async Task GET_Blogs_By_ID_Should_Return_200_OK_With_Blog_Data()
    {
        // Arrange - Create a blog first
        var blogData = new
        {
            Title = "Test Blog for Retrieval",
            Body = "This blog will be retrieved by ID"
        };
        var json = JsonSerializer.Serialize(blogData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var createResponse = await _client.PostAsync("/blogs", content);
        var createContent = await createResponse.Content.ReadAsStringAsync();
        var createResult = JsonSerializer.Deserialize<JsonElement>(createContent);
        var blogId = createResult.GetProperty("id").GetInt32();

        // Act
        var response = await _client.GetAsync($"/blogs/{blogId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var blogResponse = JsonSerializer.Deserialize<JsonElement>(responseContent);

        Assert.Equal("Test Blog for Retrieval", blogResponse.GetProperty("title").GetString());
        Assert.Equal("This blog will be retrieved by ID", blogResponse.GetProperty("body").GetString());
    }

    [Fact]
    public async Task GET_Blogs_By_NonExistent_ID_Should_Return_404_Not_Found()
    {
        // Act
        var response = await _client.GetAsync("/blogs/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        Assert.False(string.IsNullOrEmpty(responseContent));
    }
}