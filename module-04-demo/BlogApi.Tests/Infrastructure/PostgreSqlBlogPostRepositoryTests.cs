using BlogApi.Domain;
using BlogApi.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace BlogApi.Tests.Infrastructure;

public class PostgreSqlBlogPostRepositoryTests
{
    private readonly BlogDbContext _context;
    private readonly PostgreSqlBlogPostRepository _repository;

    public PostgreSqlBlogPostRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<BlogDbContext>()
            .UseSqlite($"Data Source={Guid.NewGuid()}.db")
            .Options;

        _context = new BlogDbContext(options);
        _context.Database.EnsureCreated();

        // Seed test data
        _context.BlogPosts.AddRange(
            new BlogPost
            {
                Id = 1,
                Title = "Getting Started with TDD",
                Body = "Test-Driven Development is a practice...",
                CommentsEnabled = true
            },
            new BlogPost
            {
                Id = 2,
                Title = "CQRS Pattern in .NET",
                Body = "Command Query Responsibility Segregation...",
                CommentsEnabled = false
            }
        );
        _context.SaveChanges();

        _repository = new PostgreSqlBlogPostRepository(_context);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateBlogPost()
    {
        // Arrange
        var blogPost = new BlogPost
        {
            Title = "Test Title",
            Body = "Test Body"
        };

        // Act & Assert
        var result = await _repository.CreateAsync(blogPost);

        result.ShouldNotBeNull();
        result.Id.ShouldNotBeNull();
        result.Id.Value.ShouldBeGreaterThan(0);
        result.Title.ShouldBe("Test Title");
        result.Body.ShouldBe("Test Body");
    }

    [Fact]
    public async Task GetByIdAsync_WhenPostExists_ShouldReturnPost()
    {
        // Arrange
        var postId = 1;

        // Act & Assert
        var result = await _repository.GetByIdAsync(postId);

        result.ShouldNotBeNull();
        result.Id.ShouldBe(postId);
        result.Title.ShouldNotBeNullOrEmpty();
        result.Body.ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetByIdAsync_WhenPostDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        var nonExistentPostId = 999;

        // Act & Assert
        var result = await _repository.GetByIdAsync(nonExistentPostId);

        result.ShouldBeNull();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllPosts()
    {
        // Act & Assert
        var result = await _repository.GetAllAsync();

        result.ShouldNotBeNull();
        result.ShouldNotBeEmpty();
        result.Count().ShouldBeGreaterThan(0);
    }

    [Fact]
    public async Task CreatePost_WithDuplicateTitle_ShouldThrowException()
    {
        // Arrange
        var duplicatePost = new BlogPost
        {
            Title = "Getting Started with TDD", // This already exists in seeded data
            Body = "This is a duplicate title that should fail in real PostgreSQL"
        };

        // Act & assert- InMemory allows duplicates even though real PostgreSQL would reject so no exception
        await Should.ThrowAsync<Exception>(async () =>
        {
            await _repository.CreateAsync(duplicatePost);
        });
    }
}