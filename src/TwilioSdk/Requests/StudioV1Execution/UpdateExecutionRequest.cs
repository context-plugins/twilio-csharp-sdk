using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.StudioV1Execution;

/// <summary>
/// The inputs of the UpdateExecution operation.
/// </summary>
public sealed record UpdateExecutionRequest
{
    /// <summary>
    /// The SID of the Flow with the Execution resources to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FW[0-9a-fA-F]{32}$")]
    public required string FlowSid { get; init; }

    /// <summary>
    /// The SID of the Execution resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FN[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The status of the Execution. Can be: <c>active</c> or <c>ended</c>.
    /// </summary>
    public required ExecutionEnumStatus Status { get; init; }
}
