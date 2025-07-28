using System.Net;
using System.Text;
using System.Text.Json;
using BlogApi.Domain;
using Moq;
using Shouldly;

namespace BlogApi.Tests.Endpoints;

public class BlogPostEndpointsTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly Mock<IBlogPostRepository> _mockRepository;

    public BlogPostEndpointsTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _mockRepository = factory.MockBlogPostRepository;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    [Fact]
    public async Task CreatePost_ShouldCallRepositoryCreateAsync()
    {
        // Arrange - Mock repository behavior
        const string expectedTitle = "My First Post";
        const string expectedBody = "This is the content of my first post";

        var expectedPost = new BlogPost { Id = 1, Title = expectedTitle, Body = expectedBody };
        _mockRepository
            .Setup(r => r.CreateAsync(It.IsAny<BlogPost>()))
            .ReturnsAsync(expectedPost);

        var postData = new { Title = expectedTitle, Body = expectedBody };
        var content = new StringContent(
            JsonSerializer.Serialize(postData, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/posts", content);

        // Assert - Verify interaction occurred
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        _mockRepository.Verify(r => r.CreateAsync(It.Is<BlogPost>(p =>
            p.Title == expectedTitle &&
            p.Body == expectedBody)), Times.Once);

        var responseBody = await response.Content.ReadAsStringAsync();
        var post = JsonSerializer.Deserialize<BlogPost>(responseBody, _jsonOptions);
        post.ShouldNotBeNull();
        post.Id.ShouldBe(1);
        post.Title.ShouldBe(expectedTitle);
        post.Body.ShouldBe(expectedBody);
    }





    [Fact]
    public async Task GetById_WithExistingPost_ShouldCallRepositoryGetByIdAsync()
    {
        // Arrange - London Style: Mock repository to return a specific post
        const int postId = 1;
        const string expectedTitle = "Get Test Title";
        const string expectedBody = "Get Test Body";

        var expectedPost = new BlogPost { Id = postId, Title = expectedTitle, Body = expectedBody };
        _mockRepository
            .Setup(r => r.GetByIdAsync(postId))
            .ReturnsAsync(expectedPost);

        // Act
        var response = await _client.GetAsync($"/api/posts/{postId}");

        // Assert - London Style: Verify interaction and response
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        _mockRepository.Verify(r => r.GetByIdAsync(postId), Times.Once);

        var responseBody = await response.Content.ReadAsStringAsync();
        var retrievedPost = JsonSerializer.Deserialize<BlogPost>(responseBody, _jsonOptions);

        retrievedPost.ShouldNotBeNull();
        retrievedPost.Id.ShouldBe(postId);
        retrievedPost.Title.ShouldBe(expectedTitle);
        retrievedPost.Body.ShouldBe(expectedBody);
    }

    [Fact]
    public async Task GetById_WithNonExistentPost_ShouldReturnNotFound()
    {
        // Arrange - London Style: Mock repository to return null for non-existent post
        var nonExistentId = 999;
        _mockRepository
            .Setup(r => r.GetByIdAsync(nonExistentId))
            .ReturnsAsync((BlogPost?)null);

        // Act
        var response = await _client.GetAsync($"/api/posts/{nonExistentId}");

        // Assert - London Style: Verify interaction and response
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        _mockRepository.Verify(r => r.GetByIdAsync(nonExistentId), Times.Once);
    }

    [Fact]
    public async Task GetAll_ShouldCallRepositoryGetAllAsync()
    {
        // Arrange - London Style: Mock repository to return predefined posts
        var expectedPosts = new List<BlogPost>
        {
            new() { Id = 1, Title = "Getting Started with TDD", Body = "TDD content..." },
            new() { Id = 2, Title = "CQRS Pattern in .NET", Body = "CQRS content..." },
            new() { Id = 3, Title = "Building Minimal APIs", Body = "API content..." }
        };

        _mockRepository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(expectedPosts);

        // Act
        var response = await _client.GetAsync("/api/posts");

        // Assert - London Style: Verify interaction
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);

        var responseBody = await response.Content.ReadAsStringAsync();
        var posts = JsonSerializer.Deserialize<BlogPost[]>(responseBody, _jsonOptions);

        posts.ShouldNotBeNull();
        posts.Length.ShouldBe(3);
        posts.ShouldContain(p => p.Title == "Getting Started with TDD");
        posts.ShouldContain(p => p.Title == "CQRS Pattern in .NET");
        posts.ShouldContain(p => p.Title == "Building Minimal APIs");
    }

    [Fact]
    public async Task CreatePost_WithRepositoryException_ShouldPropagateException()
    {
        // Arrange - Mock repository to throw an exception (simulating database constraint violation)
        const string duplicateTitle = "Getting Started with TDD"; 
        const string duplicateBody = "This is a duplicate title that should fail in real database";

        _mockRepository
            .Setup(r => r.CreateAsync(It.IsAny<BlogPost>()))
            .ThrowsAsync(new InvalidOperationException("Duplicate title not allowed"));

        var postData = new { Title = duplicateTitle, Body = duplicateBody };
        var content = new StringContent(
            JsonSerializer.Serialize(postData, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        // Act & Assert - Expect exception to be propagated from repository
        await Should.ThrowAsync<InvalidOperationException>(async () =>
        {
            await _client.PostAsync("/api/posts", content);
        });

        _mockRepository.Verify(r => r.CreateAsync(It.Is<BlogPost>(p => p.Title == duplicateTitle)), Times.Once);
    }
}
