namespace TwilioSdk.Requests.FlexV1ConfiguredPlugin;

/// <summary>
/// The inputs of the FetchConfiguredPlugin operation.
/// </summary>
public sealed record FetchConfiguredPluginRequest
{
    /// <summary>
    /// The SID of the Flex Plugin Configuration the resource to belongs to.
    /// </summary>
    public required string ConfigurationSid { get; init; }

    /// <summary>
    /// The unique string that we created to identify the Flex Plugin resource.
    /// </summary>
    public required string PluginSid { get; init; }

    /// <summary>
    /// The Flex-Metadata HTTP request header
    /// </summary>
    public string? FlexMetadata { get; init; }
}
