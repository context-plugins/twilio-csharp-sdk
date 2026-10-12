using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.FlexV1PluginVersions;

/// <summary>
/// The inputs of the CreatePluginVersion operation.
/// </summary>
public sealed record CreatePluginVersionRequest
{
    /// <summary>
    /// The SID of the Flex Plugin the resource to belongs to.
    /// </summary>
    public required string PluginSid { get; init; }

    /// <summary>
    /// The Flex-Metadata HTTP request header
    /// </summary>
    public string? FlexMetadata { get; init; }

    /// <summary>
    /// The Flex Plugin Version's version.
    /// </summary>
    public required string Version { get; init; }

    /// <summary>
    /// The URL of the Flex Plugin Version bundle
    /// </summary>
    [Format(FormatKind.Uri)]
    public required string PluginUrl { get; init; }

    /// <summary>
    /// The changelog of the Flex Plugin Version.
    /// </summary>
    public string? Changelog { get; init; }

    /// <summary>
    /// Whether this Flex Plugin Version requires authorization.
    /// </summary>
    public bool? Private { get; init; }

    /// <summary>
    /// The version of Flex Plugins CLI used to create this plugin
    /// </summary>
    public string? CliVersion { get; init; }

    /// <summary>
    /// The validation status of the plugin, indicating whether it has been validated
    /// </summary>
    public string? ValidateStatus { get; init; }
}
