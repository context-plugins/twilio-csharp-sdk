namespace TwilioSdk.Requests.FlexV1PluginArchiveApi;

/// <summary>
/// The inputs of the UpdatePluginArchive operation.
/// </summary>
public sealed record UpdatePluginArchiveRequest
{
    /// <summary>
    /// The SID of the Flex Plugin resource to archive.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// The Flex-Metadata HTTP request header
    /// </summary>
    public string? FlexMetadata { get; init; }
}
