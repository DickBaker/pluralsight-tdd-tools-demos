// using BlogApi.Domain;
// using Shouldly;

// namespace BlogApi.Tests.Domain;

// public class InMemoryBlogPostRepositoryTests
// {
//     [Fact]
//     public async Task CreateAsync_ShouldAssignIdAndReturnPost()
//     {
//         // Arrange
//         var repository = new InMemoryBlogPostRepository();
//         var post = new BlogPost { Title = "Test Title", Body = "Test Body" };

//         // Act
//         var result = await repository.CreateAsync(post);

//         // Assert
//         result.ShouldNotBeNull();
//         result.Id.ShouldNotBeNull();
//         result.Id.Value.ShouldBeGreaterThan(0);
//         result.Title.ShouldBe("Test Title");
//         result.Body.ShouldBe("Test Body");
//     }

//     [Fact]
//     public async Task CreateAsync_ShouldAssignUniqueIds()
//     {
//         // Arrange
//         var repository = new InMemoryBlogPostRepository();
//         var post1 = new BlogPost { Title = "Post 1", Body = "Body 1" };
//         var post2 = new BlogPost { Title = "Post 2", Body = "Body 2" };

//         // Act
//         var result1 = await repository.CreateAsync(post1);
//         var result2 = await repository.CreateAsync(post2);

//         // Assert
//         result1.Id.ShouldNotBe(result2.Id);
//         result2.Id.ShouldBe(result1.Id + 1);
//     }

//     [Fact]
//     public async Task GetByIdAsync_WhenPostExists_ShouldReturnPost()
//     {
//         // Arrange
//         var repository = new InMemoryBlogPostRepository();
//         var post = new BlogPost { Title = "Test Title", Body = "Test Body" };
//         var createdPost = await repository.CreateAsync(post);

//         // Act
//         var result = await repository.GetByIdAsync(createdPost.Id!.Value);

//         // Assert
//         result.ShouldNotBeNull();
//         result.Id.ShouldBe(createdPost.Id);
//         result.Title.ShouldBe("Test Title");
//         result.Body.ShouldBe("Test Body");
//     }

//     [Fact]
//     public async Task GetByIdAsync_WhenPostDoesNotExist_ShouldReturnNull()
//     {
//         // Arrange
//         var repository = new InMemoryBlogPostRepository();

//         // Act
//         var result = await repository.GetByIdAsync(999);

//         // Assert
//         result.ShouldBeNull();
//     }

//     [Fact]
//     public async Task GetAllAsync_ShouldReturnSeededPosts()
//     {
//         // Arrange
//         var repository = new InMemoryBlogPostRepository();

//         // Act
//         var result = await repository.GetAllAsync();

//         // Assert
//         result.ShouldNotBeNull();
//         result.Count().ShouldBe(3);
//         result.ShouldContain(p => p.Title == "Getting Started with TDD");
//         result.ShouldContain(p => p.Title == "CQRS Pattern in .NET");
//         result.ShouldContain(p => p.Title == "Building Minimal APIs");
//     }

//     [Fact]
//     public async Task GetAllAsync_ShouldIncludeNewlyCreatedPosts()
//     {
//         // Arrange
//         var repository = new InMemoryBlogPostRepository();
//         var newPost = new BlogPost { Title = "New Post", Body = "New Body" };
//         await repository.CreateAsync(newPost);

//         // Act
//         var result = await repository.GetAllAsync();

//         // Assert
//         result.Count().ShouldBe(4);
//         result.ShouldContain(p => p.Title == "New Post");
//         result.ShouldContain(p => p.Title == "Getting Started with TDD");
//     }
// }

