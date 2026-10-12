namespace TwilioSdk.Requests.FlexV1PluginReleaseApi;

/// <summary>
/// The inputs of the FetchPluginRelease operation.
/// </summary>
public sealed record FetchPluginReleaseRequest
{
    /// <summary>
    /// The SID of the Flex Plugin Release resource to fetch.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// The Flex-Metadata HTTP request header
    /// </summary>
    public string? FlexMetadata { get; init; }
}
