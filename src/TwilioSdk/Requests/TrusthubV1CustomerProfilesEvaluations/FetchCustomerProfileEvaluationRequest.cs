using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TrusthubV1CustomerProfilesEvaluations;

/// <summary>
/// The inputs of the FetchCustomerProfileEvaluation operation.
/// </summary>
public sealed record FetchCustomerProfileEvaluationRequest
{
    /// <summary>
    /// The unique string that we created to identify the customer_profile resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string CustomerProfileSid { get; init; }

    /// <summary>
    /// The unique string that identifies the Evaluation resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^EL[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
