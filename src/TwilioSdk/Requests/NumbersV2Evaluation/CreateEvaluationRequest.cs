using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV2Evaluation;

/// <summary>
/// The inputs of the CreateEvaluation operation.
/// </summary>
public sealed record CreateEvaluationRequest
{
    /// <summary>
    /// The unique string that identifies the Bundle resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string BundleSid { get; init; }
}
