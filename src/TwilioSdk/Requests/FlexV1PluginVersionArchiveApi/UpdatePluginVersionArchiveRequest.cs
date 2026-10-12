namespace TwilioSdk.Requests.FlexV1PluginVersionArchiveApi;

/// <summary>
/// The inputs of the UpdatePluginVersionArchive operation.
/// </summary>
public sealed record UpdatePluginVersionArchiveRequest
{
    /// <summary>
    /// The SID of the Flex Plugin the resource to belongs to.
    /// </summary>
    public required string PluginSid { get; init; }

    /// <summary>
    /// The SID of the Flex Plugin Version resource to archive.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// The Flex-Metadata HTTP request header
    /// </summary>
    public string? FlexMetadata { get; init; }
}
