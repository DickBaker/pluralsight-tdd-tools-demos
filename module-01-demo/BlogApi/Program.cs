using BlogApi.Domain;
using BlogApi.Endpoints;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IBlogPostRepository, InMemoryBlogPostRepository>();

WebApplication app = builder.Build();

app.MapCreatePostEndpoint();
app.MapGetPostEndpoint();

app.Run();

public partial class Program;
