using System.Text.Json;
using CommentApi.Domain;
using CommentApi.Endpoints;
using CommentApi.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace CommentApi.Tests.Provider;

public class PactTestStartup
{
    private static Mock<ICommentRepository> _mockRepository = new();
    private static Mock<IBlogPostService> _mockBlogPostService = new();

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddRouting();
        services.AddScoped<ICommentRepository>(_ => _mockRepository.Object);
        services.AddScoped<IBlogPostService>(_ => _mockBlogPostService.Object);
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseRouting();

        app.UseEndpoints(endpoints =>
        {
            // Map the actual API endpoints
            endpoints.MapCreateCommentEndpoint();
            endpoints.MapGetCommentsByPostIdEndpoint();
            endpoints.MapDeleteCommentEndpoint();

            endpoints.MapPost("/provider-states", async (HttpContext context) =>
            {
                var requestBody = await new StreamReader(context.Request.Body).ReadToEndAsync();
                var providerState = JsonSerializer.Deserialize<ProviderStateRequest>(requestBody);

                if (providerState?.State is not null)
                {
                    await HandleProviderState(providerState.State, context.RequestServices);
                }

                context.Response.StatusCode = 200;
            });
        });
    }

    private static Task HandleProviderState(string state, IServiceProvider serviceProvider)
    {
        // Reset mocks before setting up new state
        _mockRepository.Reset();
        _mockBlogPostService.Reset();

        switch (state)
        {
            case "comment with ID 123 exists":
                // Set up the repository to have a comment with ID 123
                _mockRepository.Setup(r => r.GetByIdAsync(123))
                    .ReturnsAsync(new Comment
                    {
                        Id = 123,
                        PostId = 1,
                        Content = "This is a test comment to delete",
                        Author = "Test User",
                        CreatedAt = DateTime.UtcNow.AddDays(-1)
                    });

                // Note: DeleteAsync method doesn't exist yet in ICommentRepository
                // This will fail until we implement the DELETE endpoint and repository method
                break;
        }

        return Task.CompletedTask;
    }
}