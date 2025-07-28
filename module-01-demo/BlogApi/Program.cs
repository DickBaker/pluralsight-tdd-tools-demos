using BlogApi.Domain;
using BlogApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IBlogPostRepository, InMemoryBlogPostRepository>();

var app = builder.Build();

app.MapCreatePostEndpoint();
app.MapGetPostEndpoint();

app.Run();

public partial class Program { }
