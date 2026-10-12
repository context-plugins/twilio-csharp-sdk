using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TrusthubV1TrustProductsEvaluations;

/// <summary>
/// The inputs of the CreateTrustProductEvaluation operation.
/// </summary>
public sealed record CreateTrustProductEvaluationRequest
{
    /// <summary>
    /// The unique string that we created to identify the trust_product resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string TrustProductSid { get; init; }

    /// <summary>
    /// The unique string of a policy that is associated to the customer_profile resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RN[0-9a-fA-F]{32}$")]
    public required string PolicySid { get; init; }
}
