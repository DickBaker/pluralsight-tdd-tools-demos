using System.Text.Json.Serialization;

namespace BlogApi.ContractTests.Provider;

/// <summary>
/// Request model for provider state setup during Pact verification
/// Used to configure test data based on consumer expectations
/// </summary>
public class ProviderStateRequest
{
    [JsonPropertyName("state")]
    public string State { get; set; } = string.Empty;

    [JsonPropertyName("params")]
    public IDictionary<string, object> Params { get; set; } = new Dictionary<string, object>();
}