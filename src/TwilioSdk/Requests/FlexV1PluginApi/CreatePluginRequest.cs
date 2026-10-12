namespace TwilioSdk.Requests.FlexV1PluginApi;

/// <summary>
/// The inputs of the CreatePlugin operation.
/// </summary>
public sealed record CreatePluginRequest
{
    /// <summary>
    /// The Flex-Metadata HTTP request header
    /// </summary>
    public string? FlexMetadata { get; init; }

    /// <summary>
    /// The Flex Plugin's unique name.
    /// </summary>
    public required string UniqueName { get; init; }

    /// <summary>
    /// The Flex Plugin's friendly name.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the plugin resource. It can be up to 500 characters long
    /// </summary>
    public string? Description { get; init; }
}
