using BlogApi.Domain;
using BlogApi.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;

namespace BlogApi.Tests;

public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    public Mock<IBlogPostRepository> MockBlogPostRepository { get; }

    public TestWebApplicationFactory()
    {
        MockBlogPostRepository = new Mock<IBlogPostRepository>();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Set environment to Testing to avoid any production configurations
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Remove the existing DbContext and related EF Core services
            var descriptorsToRemove = services
                .Where(d => d.ServiceType.IsGenericType &&
                           d.ServiceType.GetGenericTypeDefinition() == typeof(DbContextOptions<>))
                .ToList();

            foreach (var descriptor in descriptorsToRemove)
            {
                services.Remove(descriptor);
            }

            services.RemoveAll(typeof(BlogDbContext));
            services.RemoveAll(typeof(IBlogPostRepository));

            // Use in-memory database for testing
            services.AddDbContext<BlogDbContext>(options =>
                options.UseInMemoryDatabase("TestDb"));

            // Override the repository registration with our mock - last registration wins
            services.AddScoped(_ => MockBlogPostRepository.Object);
        });
    }
}