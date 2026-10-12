using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.StudioV2FlowValidateApi;

/// <summary>
/// The inputs of the UpdateFlowValidate operation.
/// </summary>
public sealed record UpdateFlowValidateRequest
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
}
