using CommentApi.Domain;
using CommentApi.Endpoints;
using CommentApi.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<ICommentRepository, InMemoryCommentRepository>();

// Add HTTP client for BlogApi communication
builder.Services.AddHttpClient<IBlogPostService, HttpBlogPostService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5000"); // BlogApi URL
});

var app = builder.Build();

app.MapCreateCommentEndpoint();
app.MapGetCommentsByPostIdEndpoint();

app.Run();

public partial class Program { }
