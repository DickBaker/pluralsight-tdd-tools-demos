using System.Net;

namespace CommentApi.Services;

public class HttpBlogPostService : IBlogPostService
{
    private readonly HttpClient _httpClient;

    public HttpBlogPostService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> PostExistsAsync(int postId)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"/api/posts/{postId}");
            request.Headers.Add("Accept", "application/json");
            var response = await _httpClient.SendAsync(request);
            return response.StatusCode == HttpStatusCode.OK;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }
}