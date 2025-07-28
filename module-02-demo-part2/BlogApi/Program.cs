using BlogApi.Domain;
using BlogApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IBlogPostRepository, InMemoryBlogPostRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapCreatePostEndpoint();
app.MapGetPostEndpoint();
app.MapGetAllPostsEndpoint();

app.Run();

public partial class Program { }
