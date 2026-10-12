using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TrusthubV1TrustProductsEvaluations;

/// <summary>
/// The inputs of the FetchTrustProductEvaluation operation.
/// </summary>
public sealed record FetchTrustProductEvaluationRequest
{
    /// <summary>
    /// The unique string that we created to identify the trust_product resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string TrustProductSid { get; init; }

    /// <summary>
    /// The unique string that identifies the Evaluation resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^EL[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
