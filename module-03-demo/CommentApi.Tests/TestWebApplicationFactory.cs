using CommentApi.Domain;
using CommentApi.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace CommentApi.Tests;

public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    public ICommentRepository CommentRepository => Services.GetRequiredService<ICommentRepository>();
    public Mock<IBlogPostService> BlogPostServiceMock { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        
        builder.ConfigureServices(services =>
        {
            // Remove the real HttpClient registration
            var httpClientDescriptor = services.Where(d => d.ServiceType.Name.Contains("HttpClient") && 
                                                            d.ImplementationType == typeof(HttpBlogPostService)).ToList();
            foreach (var descriptor in httpClientDescriptor)
            {
                services.Remove(descriptor);
            }
            
            // Remove the IBlogPostService registration
            var blogPostServiceDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IBlogPostService));
            if (blogPostServiceDescriptor != null)
            {
                services.Remove(blogPostServiceDescriptor);
            }

            // Add mock for testing
            services.AddSingleton(BlogPostServiceMock.Object);
        });
    }
}