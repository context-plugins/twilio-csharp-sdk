using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.StudioV1Execution;

/// <summary>
/// The inputs of the DeleteExecution operation.
/// </summary>
public sealed record DeleteExecutionRequest
{
    /// <summary>
    /// The SID of the Flow with the Execution resources to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FW[0-9a-fA-F]{32}$")]
    public required string FlowSid { get; init; }

    /// <summary>
    /// The SID of the Execution resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FN[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
