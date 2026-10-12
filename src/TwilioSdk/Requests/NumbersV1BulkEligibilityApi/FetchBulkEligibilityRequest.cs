using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV1BulkEligibilityApi;

/// <summary>
/// The inputs of the FetchBulkEligibility operation.
/// </summary>
public sealed record FetchBulkEligibilityRequest
{
    /// <summary>
    /// The SID of the bulk eligibility check that you want to know about.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^EC[0-9a-fA-F]{32}$")]
    public required string RequestId { get; init; }
}
