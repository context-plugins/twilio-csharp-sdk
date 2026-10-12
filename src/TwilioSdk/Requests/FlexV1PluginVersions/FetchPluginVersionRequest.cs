namespace TwilioSdk.Requests.FlexV1PluginVersions;

/// <summary>
/// The inputs of the FetchPluginVersion operation.
/// </summary>
public sealed record FetchPluginVersionRequest
{
    /// <summary>
    /// The SID of the Flex Plugin the resource to belongs to.
    /// </summary>
    public required string PluginSid { get; init; }

    /// <summary>
    /// The SID of the Flex Plugin Version resource to fetch.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// The Flex-Metadata HTTP request header
    /// </summary>
    public string? FlexMetadata { get; init; }
}
