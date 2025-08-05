using BlogApi.Domain;
using Shouldly;

namespace BlogApi.Tests.Domain;

public class InMemoryBlogPostRepositoryTests
{
    [Fact]
    public async Task CreateAsync_ShouldAssignIdAndReturnPost()
    {
        // Arrange
        var repository = new InMemoryBlogPostRepository();
        var post = new BlogPost { Title = "Test Title", Body = "Test Body" };

        // Act
        BlogPost result = await repository.CreateAsync(post);

        // Assert
        result.ShouldNotBeNull();
        result.Id.ShouldBeGreaterThan(0);
        result.Title.ShouldBe("Test Title");
        result.Body.ShouldBe("Test Body");
    }

    [Fact]
    public async Task CreateAsync_ShouldAssignUniqueIds()
    {
        // Arrange
        var repository = new InMemoryBlogPostRepository();
        var post1 = new BlogPost { Title = "Post 1", Body = "Body 1" };
        var post2 = new BlogPost { Title = "Post 2", Body = "Body 2" };

        // Act
        BlogPost result1 = await repository.CreateAsync(post1);
        BlogPost result2 = await repository.CreateAsync(post2);

        // Assert
        result2.Id.ShouldBe(result1.Id + 1);
    }

    [Fact]
    public async Task GetByIdAsync_WhenPostExists_ShouldReturnPost()
    {
        // Arrange
        var repository = new InMemoryBlogPostRepository();
        var post = new BlogPost { Title = "Test Title", Body = "Test Body" };
        BlogPost createdPost = await repository.CreateAsync(post);

        // Act
        BlogPost? result = await repository.GetByIdAsync(createdPost.Id);

        // Assert
        result.ShouldNotBeNull();
        result.Id.ShouldBe(createdPost.Id);
        result.Title.ShouldBe("Test Title");
        result.Body.ShouldBe("Test Body");
    }

    [Fact]
    public async Task GetByIdAsync_WhenPostDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        var repository = new InMemoryBlogPostRepository();

        // Act
        BlogPost? result = await repository.GetByIdAsync(999);

        // Assert
        result.ShouldBeNull();
    }
}
