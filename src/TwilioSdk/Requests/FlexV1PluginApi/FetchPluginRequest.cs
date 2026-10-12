namespace TwilioSdk.Requests.FlexV1PluginApi;

/// <summary>
/// The inputs of the FetchPlugin operation.
/// </summary>
public sealed record FetchPluginRequest
{
    /// <summary>
    /// The SID of the Flex Plugin resource to fetch.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// The Flex-Metadata HTTP request header
    /// </summary>
    public string? FlexMetadata { get; init; }
}
