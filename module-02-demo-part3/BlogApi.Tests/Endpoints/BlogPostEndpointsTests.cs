using System.Net;
using System.Text;
using System.Text.Json;
using BlogApi.Domain;
using Shouldly;

namespace BlogApi.Tests.Endpoints;

public class BlogPostEndpointsTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;

    public BlogPostEndpointsTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    [Fact]
    public async Task CreatePost_ShouldReturnCreatedWithBlogPost()
    {
        // GIVEN: I have a blog post with title "My First Post" and body "This is the content of my first post"
        var postData = new { Title = "My First Post", Body = "This is the content of my first post" };

        var content = new StringContent(
            JsonSerializer.Serialize(postData, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        // WHEN I send a POST request to "/api/posts" with the blog post data
        var response = await _client.PostAsync("/api/posts", content);

        // THEN the response status code should be 201
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var responseBody = await response.Content.ReadAsStringAsync();
        var post = JsonSerializer.Deserialize<BlogPost>(responseBody, _jsonOptions);

        // AND the response body should contain the created blog post
        post.ShouldNotBeNull();

        // AND the created blog post should have an id
        post.Id.ShouldNotBeNull();

        post.Title.ShouldBe("My First Post");
        post.Body.ShouldBe("This is the content of my first post");
    }

    [Fact]
    public async Task GetById_WithExistingPost_ShouldReturnPost()
    {
        // Arrange - Set up test data directly in repository
        var testPost = new BlogPost { Title = "Get Test Title", Body = "Get Test Body" };
        var createdPost = await _factory.BlogPostRepository.CreateAsync(testPost);
        var postId = createdPost.Id!.Value;

        // Act - Get the post by ID
        var response = await _client.GetAsync($"/api/posts/{postId}");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var responseBody = await response.Content.ReadAsStringAsync();
        var retrievedPost = JsonSerializer.Deserialize<BlogPost>(responseBody, _jsonOptions);

        retrievedPost.ShouldNotBeNull();
        retrievedPost.Id.ShouldBe(postId);
        retrievedPost.Title.ShouldBe("Get Test Title");
        retrievedPost.Body.ShouldBe("Get Test Body");
    }

    [Fact]
    public async Task GetById_WithNonExistentPost_ShouldReturnNotFound()
    {
        // Arrange
        var nonExistentId = 999;

        // Act
        var response = await _client.GetAsync($"/api/posts/{nonExistentId}");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetAll_ShouldReturnSeededPosts()
    {
        // Act
        var response = await _client.GetAsync("/api/posts");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var responseBody = await response.Content.ReadAsStringAsync();
        var posts = JsonSerializer.Deserialize<BlogPost[]>(responseBody, _jsonOptions);

        posts.ShouldNotBeNull();
        posts.Length.ShouldBeGreaterThanOrEqualTo(3);
        posts.ShouldContain(p => p.Title == "Getting Started with TDD");
        posts.ShouldContain(p => p.Title == "CQRS Pattern in .NET");
        posts.ShouldContain(p => p.Title == "Building Minimal APIs");
    }

    [Fact]
    public async Task GetAll_ShouldIncludeNewlyCreatedPosts()
    {
        // Arrange - Create a new post
        var newPost = new BlogPost { Title = "New Post for GetAll", Body = "New Body Content" };
        await _factory.BlogPostRepository.CreateAsync(newPost);

        // Act
        var response = await _client.GetAsync("/api/posts");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var responseBody = await response.Content.ReadAsStringAsync();
        var posts = JsonSerializer.Deserialize<BlogPost[]>(responseBody, _jsonOptions);

        posts.ShouldNotBeNull();
        posts.Length.ShouldBeGreaterThanOrEqualTo(4);
        posts.ShouldContain(p => p.Title == "New Post for GetAll");
        posts.ShouldContain(p => p.Title == "Getting Started with TDD");
    }
}
