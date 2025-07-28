
using System.Text.Json;
using BlogApi.ContractTests.Provider;
using BlogApi.Domain;
using BlogApi.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace BlogApi.Tests.Provider;

public class PactTestStartup
{
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddRouting();
        services.AddSingleton<IBlogPostRepository, InMemoryBlogPostRepository>();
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
        // All provider states are handled by the existing seeded data
        // No additional setup required since:
        // - "Post with ID 1 exists": Repository already has seeded data with ID 1
        // - "Post with ID 999 does not exist": Repository doesn't have this ID
        return Task.CompletedTask;
    }
}