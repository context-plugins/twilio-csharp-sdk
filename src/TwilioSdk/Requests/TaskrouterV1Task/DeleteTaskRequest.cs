using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1Task;

/// <summary>
/// The inputs of the DeleteTask operation.
/// </summary>
public sealed record DeleteTaskRequest
{
    /// <summary>
    /// The SID of the Workspace with the Task to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the Task resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WT[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// If provided, deletes this Task if (and only if) the <see href="https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/ETag">ETag</see> header of the Task matches the provided value. This matches the semantics of (and is implemented with) the HTTP <see href="https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/If-Match">If-Match header</see>.
    /// </summary>
    public string? IfMatch { get; init; }
}
