using System.Collections.Generic;

namespace TwilioSdk.Requests.FlexV1PluginConfigurationApi;

/// <summary>
/// The inputs of the CreatePluginConfiguration operation.
/// </summary>
public sealed record CreatePluginConfigurationRequest
{
    /// <summary>
    /// The Flex-Metadata HTTP request header
    /// </summary>
    public string? FlexMetadata { get; init; }

    /// <summary>
    /// The Flex Plugin Configuration's name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// A list of objects that describe the plugin versions included in the configuration. Each object contains the sid of the plugin version.
    /// </summary>
    public IReadOnlyList<object>? Plugins { get; init; }

    /// <summary>
    /// The Flex Plugin Configuration's description.
    /// </summary>
    public string? Description { get; init; }
}
