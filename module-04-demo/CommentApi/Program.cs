using CommentApi.Domain;
using CommentApi.Endpoints;
using CommentApi.Services;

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

builder.Services.AddSingleton<ICommentRepository, InMemoryCommentRepository>();

// Add HTTP client for BlogApi communication
var blogApiBaseUrl = builder.Configuration["BlogApiBaseUrl"] ?? "http://localhost:5256";
builder.Services.AddHttpClient<IBlogPostService, HttpBlogPostService>(client =>
{
    client.BaseAddress = new Uri(blogApiBaseUrl);
});

var app = builder.Build();

// Seed comment data on startup
await SeedCommentsAsync(app.Services);

static async Task SeedCommentsAsync(IServiceProvider services)
{
    using var scope = services.CreateScope();
    var commentRepository = scope.ServiceProvider.GetRequiredService<ICommentRepository>();

    // Check if comments already exist to avoid duplicate seeding
    var existingComments = await commentRepository.GetCommentsByPostIdAsync(1);
    if (!existingComments.Any())
    {
        // Seed comments for post 1 (TDD post)
        await commentRepository.CreateAsync(new Comment
        {
            PostId = 1,
            Author = "Alice Johnson",
            Content = "Great introduction to TDD. I found the red-green-refactor cycle explanation really helpful.",
            CreatedAt = DateTime.UtcNow.AddHours(-2)
        });

        await commentRepository.CreateAsync(new Comment
        {
            PostId = 1,
            Author = "Bob Chen",
            Content = "Thanks for sharing this. Do you have any tips for getting started with TDD in legacy codebases?",
            CreatedAt = DateTime.UtcNow.AddMinutes(-30)
        });

        // Seed comments for post 3 (Minimal APIs post)
        await commentRepository.CreateAsync(new Comment
        {
            PostId = 3,
            Author = "Sarah Williams",
            Content = "Minimal APIs are so much cleaner than controllers for simple endpoints.",
            CreatedAt = DateTime.UtcNow.AddDays(-1)
        });

        await commentRepository.CreateAsync(new Comment
        {
            PostId = 3,
            Author = "Mike Davis",
            Content = "I love how this reduces boilerplate code. Great for microservices.",
            CreatedAt = DateTime.UtcNow.AddHours(-6)
        });
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowLocalhost");

app.MapCreateCommentEndpoint();
app.MapGetCommentsByPostIdEndpoint();
app.MapDeleteCommentEndpoint();

app.Run();

public partial class Program { }
