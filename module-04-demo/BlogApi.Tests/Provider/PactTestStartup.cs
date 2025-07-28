
using System.Text.Json;
using BlogApi.ContractTests.Provider;
using BlogApi.Domain;
using BlogApi.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace BlogApi.Tests.Provider;

public class PactTestStartup
{
    private static Mock<IBlogPostRepository> _mockRepository = new();

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddRouting();
        services.AddScoped<IBlogPostRepository>(_ => _mockRepository.Object);
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseRouting();

        app.UseEndpoints(endpoints =>
        {
            // Map the actual API endpoints
            endpoints.MapCreatePostEndpoint();
            endpoints.MapGetPostEndpoint();
            endpoints.MapGetAllPostsEndpoint();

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
        // Reset mock before setting up new state
        _mockRepository.Reset();

        switch (state)
        {
            case "Post with ID 1 exists":
                _mockRepository.Setup(r => r.GetByIdAsync(1))
                    .ReturnsAsync(new BlogPost
                    {
                        Id = 1,
                        Title = "Getting Started with TDD",
                        Body = "Test-Driven Development is a practice that can improve your code quality and design...",
                        CommentsEnabled = true
                    });
                break;

            case "Post with ID 2 has comments disabled":
                _mockRepository.Setup(r => r.GetByIdAsync(2))
                    .ReturnsAsync(new BlogPost
                    {
                        Id = 2,
                        Title = "CQRS Pattern in .NET",
                        Body = "Command Query Responsibility Segregation (CQRS) is a pattern that separates read and update operations...",
                        CommentsEnabled = false
                    });
                break;

            case "Post with ID 3 has comments enabled":
                _mockRepository.Setup(r => r.GetByIdAsync(3))
                    .ReturnsAsync(new BlogPost
                    {
                        Id = 3,
                        Title = "Building Minimal APIs",
                        Body = "With .NET 6+, you can build lightweight APIs using the minimal API approach...",
                        CommentsEnabled = true
                    });
                break;

            case "Post with ID 999 does not exist":
                _mockRepository.Setup(r => r.GetByIdAsync(999))
                    .ReturnsAsync((BlogPost?)null);
                break;

            case "blog posts exist":
                // Frontend contract: GetAllPosts should return a collection of blog posts
                _mockRepository.Setup(r => r.GetAllAsync())
                    .ReturnsAsync(new List<BlogPost>
                    {
                        new BlogPost
                        {
                            Id = 1,
                            Title = "Getting Started with TDD",
                            Body = "Test-Driven Development is a practice that can improve your code quality and design...",
                            CommentsEnabled = true
                        },
                        new BlogPost
                        {
                            Id = 2,
                            Title = "CQRS Pattern in .NET",
                            Body = "Command Query Responsibility Segregation (CQRS) is a pattern that separates read and update operations...",
                            CommentsEnabled = false
                        }
                    });
                break;
        }

        return Task.CompletedTask;
    }
}