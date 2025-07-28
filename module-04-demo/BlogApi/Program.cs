using BlogApi.Domain;
using BlogApi.Endpoints;
using BlogApi.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Production/Development: Use EF Core with PostgreSQL
builder.Services.AddDbContext<BlogDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IBlogPostRepository, PostgreSqlBlogPostRepository>();

var app = builder.Build();

// Initialize database on startup (skip for testing)
if (app.Environment.EnvironmentName != "Testing")
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<BlogDbContext>();
        context.Database.EnsureCreated();

    // Seed data if no posts exist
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
        context.SaveChanges();
    }
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowLocalhost");

app.MapCreatePostEndpoint();
app.MapGetPostEndpoint();
app.MapGetAllPostsEndpoint();

app.Run();

public partial class Program { }
