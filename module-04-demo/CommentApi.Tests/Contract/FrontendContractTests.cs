using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using PactNet;
using PactNet.Verifier;
using CommentApi.Tests.Provider;

namespace CommentApi.Tests.Contract;

public class FrontendContractTests : IAsyncDisposable
{
    private readonly IWebHost _webHost;
    private const string _providerUrl = "http://localhost:9999";

    public FrontendContractTests()
    {
        _webHost = WebHost.CreateDefaultBuilder()
            .UseUrls(_providerUrl)
            .UseStartup<PactTestStartup>()
            .Build();

        _webHost.Start();
    }

    [Fact]
    public void VerifyFrontendCommentApiContract()
    {
        var frontendPactPath = Path.Combine("..", "..", "..", "..", "frontend", "pacts", "ReactBlogUI-CommentAPI.json");
        var config = new PactVerifierConfig();

        var verifier = new PactVerifier("CommentAPI", config);
        verifier
            .WithHttpEndpoint(new Uri(_providerUrl))
            .WithFileSource(new FileInfo(frontendPactPath))
            .WithProviderStateUrl(new Uri(_providerUrl + "/provider-states"))
            .Verify();
    }

    public async ValueTask DisposeAsync()
    {
        if (_webHost != null)
        {
            await _webHost.StopAsync();
            _webHost.Dispose();
        }
    }
}