using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1WorkspaceApi;

/// <summary>
/// The inputs of the FetchWorkspace operation.
/// </summary>
public sealed record FetchWorkspaceRequest
{
    /// <summary>
    /// The SID of the Workspace resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
