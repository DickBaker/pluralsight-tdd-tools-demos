using BlogApi.Domain;
using BlogApi.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace BlogApi.IntegrationTests;

public class TestWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder()
        .WithDatabase("blogtest")
        .WithUsername("testuser")
        .WithPassword("testpass")
        .Build();

    public BlogDbContext DbContext => Services.GetRequiredService<BlogDbContext>();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        // Just provide the connection string - let the app wire itself up naturally
        builder.UseSetting("ConnectionStrings:DefaultConnection", _dbContainer.GetConnectionString());
    }

    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();

        // Ensure database is created and seed test data
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BlogDbContext>();
        await context.Database.EnsureCreatedAsync();

        // Seed test data
        if (!context.BlogPosts.Any())
        {
            context.BlogPosts.AddRange(
                new BlogPost
                {
                    Title = "Getting Started with TDD",
                    Body = "Test-Driven Development is a practice that can improve your code quality and design...",
                    CommentsEnabled = true
                },
                new BlogPost
                {
                    Title = "CQRS Pattern in .NET",
                    Body = "Command Query Responsibility Segregation (CQRS) is a pattern that separates read and update operations...",
                    CommentsEnabled = false
                },
                new BlogPost
                {
                    Title = "Building Minimal APIs",
                    Body = "With .NET 6+, you can build lightweight APIs using the minimal API approach...",
                    CommentsEnabled = true
                }
            );
            await context.SaveChangesAsync();
        }
    }

    public new async Task DisposeAsync()
    {
        await _dbContainer.DisposeAsync();
        await base.DisposeAsync();
    }
}