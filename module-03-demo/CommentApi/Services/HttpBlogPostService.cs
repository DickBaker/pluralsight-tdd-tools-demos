using System.Net;
using System.Text.Json;

namespace CommentApi.Services;

public class HttpBlogPostService : IBlogPostService
{
    private readonly HttpClient _httpClient;

    public HttpBlogPostService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CommentPermissionResult> CheckCommentPermission(int postId)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"/api/posts/{postId}");
            request.Headers.Add("Accept", "application/json");
            var response = await _httpClient.SendAsync(request);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return CommentPermissionResult.PostNotFound;
            }

            if (response.StatusCode != HttpStatusCode.OK)
            {
                return CommentPermissionResult.PostNotFound; // Default to not found for other errors
            }

            var content = await response.Content.ReadAsStringAsync();
            var blogPost = JsonSerializer.Deserialize<BlogPostResponse>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (blogPost?.CommentsEnabled == true)
            {
                return CommentPermissionResult.Allowed;
            }

            return CommentPermissionResult.CommentsDisabled;
        }
        catch (HttpRequestException)
        {
            return CommentPermissionResult.PostNotFound;
        }
        catch (JsonException)
        {
            return CommentPermissionResult.PostNotFound;
        }
    }







    private class BlogPostResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public bool CommentsEnabled { get; set; }
    }
}
