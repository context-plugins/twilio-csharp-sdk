using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1WorkspaceApi;

/// <summary>
/// The inputs of the DeleteWorkspace operation.
/// </summary>
public sealed record DeleteWorkspaceRequest
{
    /// <summary>
    /// The SID of the Workspace resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
