using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1Activity;

/// <summary>
/// The inputs of the DeleteActivity operation.
/// </summary>
public sealed record DeleteActivityRequest
{
    /// <summary>
    /// The SID of the Workspace with the Activity resources to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the Activity resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WA[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
