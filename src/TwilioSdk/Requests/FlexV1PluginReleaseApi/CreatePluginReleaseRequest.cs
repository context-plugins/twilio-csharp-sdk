namespace TwilioSdk.Requests.FlexV1PluginReleaseApi;

/// <summary>
/// The inputs of the CreatePluginRelease operation.
/// </summary>
public sealed record CreatePluginReleaseRequest
{
    /// <summary>
    /// The Flex-Metadata HTTP request header
    /// </summary>
    public string? FlexMetadata { get; init; }

    /// <summary>
    /// The SID or the Version of the Flex Plugin Configuration to release.
    /// </summary>
    public required string ConfigurationId { get; init; }
}
