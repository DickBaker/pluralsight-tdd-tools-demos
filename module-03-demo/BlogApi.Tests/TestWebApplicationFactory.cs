using BlogApi.Domain;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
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
            // Override the repository registration - last registration wins
            services.AddScoped(_ => MockBlogPostRepository.Object);
        });
    }
}