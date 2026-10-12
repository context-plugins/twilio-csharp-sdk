using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.StudioV2FlowApi;

/// <summary>
/// The inputs of the CreateFlow operation.
/// </summary>
public sealed record CreateFlowRequest
{
    /// <summary>
    /// The string that you assigned to describe the Flow.
    /// </summary>
    public required string FriendlyName { get; init; }

    /// <summary>
    /// The status of the Flow. Can be: <c>draft</c> or <c>published</c>.
    /// </summary>
    public required FlowEnumStatus Status { get; init; }

    /// <summary>
    /// JSON representation of flow definition.
    /// </summary>
    public required object Definition { get; init; }

    /// <summary>
    /// Description of change made in the revision.
    /// </summary>
    public string? CommitMessage { get; init; }

    /// <summary>
    /// The SID of the User that created the Flow.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^US[0-9a-fA-F]{32}$")]
    public string? AuthorSid { get; init; }
}
