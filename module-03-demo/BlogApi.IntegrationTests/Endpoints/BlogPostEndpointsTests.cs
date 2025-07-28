using System.Net;
using System.Text;
using System.Text.Json;
using BlogApi.Domain;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace BlogApi.IntegrationTests.Endpoints;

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
    public async Task CreatePost_ShouldPersistToDatabase()
    {
        // Arrange - Test actual state persistence
        const string expectedTitle = "My First Post";
        const string expectedBody = "This is the content of my first post";

        var postData = new { Title = expectedTitle, Body = expectedBody };
        var content = new StringContent(
            JsonSerializer.Serialize(postData, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/posts", content);

        // Assert - Verify actual state changes
        response.StatusCode.ShouldBe(HttpStatusCode.Created);

        var responseBody = await response.Content.ReadAsStringAsync();
        var createdPost = JsonSerializer.Deserialize<BlogPost>(responseBody, _jsonOptions);

        createdPost.ShouldNotBeNull();
        createdPost.Id.ShouldNotBeNull();
        createdPost.Id.Value.ShouldBeGreaterThan(0);
        createdPost.Title.ShouldBe(expectedTitle);
        createdPost.Body.ShouldBe(expectedBody);

        // Verify actual database persistence
        var dbPost = await _factory.DbContext.BlogPosts
            .FirstOrDefaultAsync(p => p.Id == createdPost.Id);

        dbPost.ShouldNotBeNull();
        dbPost.Title.ShouldBe(expectedTitle);
        dbPost.Body.ShouldBe(expectedBody);
    }




    [Fact]
    public async Task GetById_WithExistingPost_ShouldReturnFromDatabase()
    {
        // Arrange - Create actual data in database
        const string expectedTitle = "Get Test Title";
        const string expectedBody = "Get Test Body";

        var testPost = new BlogPost { Title = expectedTitle, Body = expectedBody };
        _factory.DbContext.BlogPosts.Add(testPost);
        await _factory.DbContext.SaveChangesAsync();

        var postId = testPost.Id!.Value;

        // Act
        var response = await _client.GetAsync($"/api/posts/{postId}");

        // Assert - Verify state retrieval
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var responseBody = await response.Content.ReadAsStringAsync();
        var retrievedPost = JsonSerializer.Deserialize<BlogPost>(responseBody, _jsonOptions);

        retrievedPost.ShouldNotBeNull();
        retrievedPost.Id.ShouldBe(postId);
        retrievedPost.Title.ShouldBe(expectedTitle);
        retrievedPost.Body.ShouldBe(expectedBody);

        //  We can also verify the data is still in database
        var dbPost = await _factory.DbContext.BlogPosts.FindAsync(postId);
        dbPost.ShouldNotBeNull();
        dbPost.Title.ShouldBe(expectedTitle);
    }

    [Fact]
    public async Task GetById_WithNonExistentPost_ShouldReturnNotFound()
    {
        // Arrange - Use real database (no setup needed for non-existent data)
        const int nonExistentId = 999999;

        // Act
        var response = await _client.GetAsync($"/api/posts/{nonExistentId}");

        // Assert - Verify actual database behavior
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);

        // Verify the post truly doesn't exist in database
        var dbPost = await _factory.DbContext.BlogPosts.FindAsync(nonExistentId);
        dbPost.ShouldBeNull();
    }

    [Fact]
    public async Task GetAll_ShouldReturnAllPostsFromDatabase()
    {
        // Arrange - Use existing seeded data (no need to add more)
        // The TestWebApplicationFactory already seeds three posts

        // Act
        var response = await _client.GetAsync("/api/posts");

        // Assert - Verify actual data retrieval
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var responseBody = await response.Content.ReadAsStringAsync();
        var posts = JsonSerializer.Deserialize<BlogPost[]>(responseBody, _jsonOptions);

        posts.ShouldNotBeNull();
        posts.Length.ShouldBeGreaterThanOrEqualTo(3);
        posts.ShouldContain(p => p.Title == "Getting Started with TDD");
        posts.ShouldContain(p => p.Title == "CQRS Pattern in .NET");
        posts.ShouldContain(p => p.Title == "Building Minimal APIs");

        // Verify database state matches API response
        var dbPostCount = await _factory.DbContext.BlogPosts.CountAsync();
        dbPostCount.ShouldBe(posts.Length);
    }

    [Fact]
    public async Task CreatePost_WithDuplicateTitle_ShouldThrowException()
    {
        // Arrange - Real database should enforce unique constraint!
        const string duplicateTitle = "Getting Started with TDD"; // This already exists in seeded data
        const string duplicateBody = "This is a duplicate title that should fail in real database";

        var postData = new { Title = duplicateTitle, Body = duplicateBody };
        var content = new StringContent(
            JsonSerializer.Serialize(postData, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        // Act & Assert - Expect exception for duplicate title
        await Should.ThrowAsync<Exception>(async () =>
        {
            await _client.PostAsync("/api/posts", content);
        });

        // Verify only one post with this title exists in the database
        var postsWithTitle = await _factory.DbContext.BlogPosts
            .Where(p => p.Title == duplicateTitle)
            .CountAsync();
        postsWithTitle.ShouldBe(1); // Only the original seeded post should exist
    }
}