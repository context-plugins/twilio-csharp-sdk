using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.StudioV2ExecutionStep;

/// <summary>
/// The inputs of the FetchExecutionStep2 operation.
/// </summary>
public sealed record FetchExecutionStep2Request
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
    /// The SID of the ExecutionStep resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FT[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
