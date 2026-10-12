using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV2Evaluation;

/// <summary>
/// The inputs of the FetchEvaluation operation.
/// </summary>
public sealed record FetchEvaluationRequest
{
    /// <summary>
    /// The unique string that we created to identify the Bundle resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string BundleSid { get; init; }

    /// <summary>
    /// The unique string that identifies the Evaluation resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^EL[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
