using System.Text.Json.Serialization;

namespace DataverseMVCIntegration.Models;

public sealed class DataverseAccount
{
    [JsonPropertyName("accountid")]
    public Guid AccountId { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("emailaddress1")]
    public string? EmailAddress { get; set; }

    [JsonPropertyName("telephone1")]
    public string? Telephone { get; set; }
}

public sealed class DataverseAccountCollection
{
    [JsonPropertyName("value")]
    public IReadOnlyList<DataverseAccount> Value { get; set; } = [];
}
