using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server.Features;
using PactNet.Infrastructure.Outputters;
using PactNet;
using PactNet.Verifier;
using BlogApi.Tests.Provider;

namespace BlogApi.Tests.Contracts;

public class FrontendContractTests : IAsyncDisposable
{
    private readonly IWebHost _webHost;
    private const string _providerUrl = "http://localhost:9998";

    public FrontendContractTests()
    {
        _webHost = WebHost.CreateDefaultBuilder()
            .UseUrls(_providerUrl)
            .UseStartup<PactTestStartup>()
            .Build();

        _webHost.Start();
    }

    [Fact]
    public void VerifyFrontendContract()
    {
        var frontendPactPath = Path.Combine("..", "..", "..", "..", "frontend", "pacts", "ReactBlogUI-BlogAPI.json");
        var config = new PactVerifierConfig();

        var verifier = new PactVerifier("BlogAPI", config);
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