namespace TwilioSdk.Requests.FlexV1PluginApi;

/// <summary>
/// The inputs of the UpdatePlugin operation.
/// </summary>
public sealed record UpdatePluginRequest
{
    /// <summary>
    /// The SID of the Flex Plugin resource to update.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// The Flex-Metadata HTTP request header
    /// </summary>
    public string? FlexMetadata { get; init; }

    /// <summary>
    /// The Flex Plugin's friendly name.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// A descriptive string that you update to describe the plugin resource. It can be up to 500 characters long
    /// </summary>
    public string? Description { get; init; }
}
