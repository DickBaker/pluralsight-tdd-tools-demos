using BlogApi.Domain;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace BlogApi.Tests;

public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    private IBlogPostRepository? _repository;

    public IBlogPostRepository Repository => _repository ??= Services.GetRequiredService<IBlogPostRepository>();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Set environment to Testing to avoid any production configurations
        builder.UseEnvironment("Testing");
    }
}