using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1PluginConfigurationArchiveApi;

/// <summary>
/// The inputs of the UpdatePluginConfigurationArchive operation.
/// </summary>
public sealed record UpdatePluginConfigurationArchiveRequest
{
    /// <summary>
    /// The SID of the Flex Plugin Configuration resource to archive.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FJ[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The Flex-Metadata HTTP request header
    /// </summary>
    public string? FlexMetadata { get; init; }
}
