using CommentApi.Domain;
using Shouldly;

namespace CommentApi.Tests.Domain;

public class InMemoryCommentRepositoryTests
{
    private Comment _defaultComment = new Comment
    {
        PostId = 123,
        Author = "Andy Watt",
        Content = "Great blog post - really enjoyed it!",
        CreatedAt = new DateTime(2025, 6, 29)
    };

    // Three comments for PostId 123
    private Comment _comment1 = new Comment { PostId = 123, Author = "John Doe", Content = "Excellent article!", CreatedAt = new DateTime(2025, 6, 28) };
    private Comment _comment2 = new Comment { PostId = 123, Author = "Jane Smith", Content = "Very informative, thanks!", CreatedAt = new DateTime(2025, 6, 29) };
    private Comment _comment3 = new Comment { PostId = 123, Author = "Bob Wilson", Content = "I learned a lot from this.", CreatedAt = new DateTime(2025, 6, 30) };

    // Two comments for PostId 456
    private Comment _comment4 = new Comment { PostId = 456, Author = "Alice Johnson", Content = "Different topic but great read.", CreatedAt = new DateTime(2025, 6, 27) };
    private Comment _comment5 = new Comment { PostId = 456, Author = "Charlie Brown", Content = "Looking forward to more posts like this.", CreatedAt = new DateTime(2025, 6, 28) };

    private async Task SeedRepositoryWithTestComments(InMemoryCommentRepository repository)
    {
        await repository.CreateAsync(_comment1);
        await repository.CreateAsync(_comment2);
        await repository.CreateAsync(_comment3);
        await repository.CreateAsync(_comment4);
        await repository.CreateAsync(_comment5);
    }

    [Fact]
    public async Task CreateAsync_ShouldAddAComment()
    {
        // Arrange
        var repository = new InMemoryCommentRepository();

        // Act
        var result = await repository.CreateAsync(_defaultComment);

        // Assert
        result.ShouldNotBeNull();
    }

    [Fact]
    public async Task GetById_WithCorrectId_ShouldReturnComment()
    {
        // Arrange
        var repository = new InMemoryCommentRepository();
        var createdComment = await repository.CreateAsync(_defaultComment);
        var id = createdComment.Id;

        // Act
        var result = await repository.GetByIdAsync(id);

        // Assert
        result.ShouldNotBeNull();
        result.Id.ShouldBe(createdComment.Id);
        result.Author.ShouldBe(createdComment.Author);
        result.Content.ShouldBe(createdComment.Content);
        result.CreatedAt.ShouldBe(createdComment.CreatedAt);
    }

    [Fact]
    public async Task GetCommentsByPostId_ShouldReturnCorrectPosts()
    {
        // Arrange
        var repository = new InMemoryCommentRepository();
        await SeedRepositoryWithTestComments(repository);

        // Act
        var post1Comments = await repository.GetCommentsByPostIdAsync(_comment1.PostId);
        var post2Comments = await repository.GetCommentsByPostIdAsync(_comment4.PostId);

        // Assert
        post1Comments.Count().ShouldBe(3);
        post2Comments.Count().ShouldBe(2);
    }

    [Fact]
    public async Task DeleteByPostId_CorrectlyDeletesPosts()
    {
        // Arrange
        var repository = new InMemoryCommentRepository();
        await SeedRepositoryWithTestComments(repository);

        // Act
        await repository.DeleteByPostIdAsync(_comment1.PostId);

        // Assert
        var comments = await repository.GetCommentsByPostIdAsync(_comment1.PostId);
        comments.Count().ShouldBe(0);
    }
}
