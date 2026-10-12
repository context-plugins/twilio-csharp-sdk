using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.StudioV1ExecutionStepContext;

/// <summary>
/// The inputs of the FetchExecutionStepContext operation.
/// </summary>
public sealed record FetchExecutionStepContextRequest
{
    /// <summary>
    /// The SID of the Flow with the Step to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FW[0-9a-fA-F]{32}$")]
    public required string FlowSid { get; init; }

    /// <summary>
    /// The SID of the Execution resource with the Step to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FN[0-9a-fA-F]{32}$")]
    public required string ExecutionSid { get; init; }

    /// <summary>
    /// The SID of the Step to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FT[0-9a-fA-F]{32}$")]
    public required string StepSid { get; init; }
}
