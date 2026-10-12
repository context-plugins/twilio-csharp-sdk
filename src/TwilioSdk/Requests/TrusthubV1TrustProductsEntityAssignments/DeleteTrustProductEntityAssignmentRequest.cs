using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TrusthubV1TrustProductsEntityAssignments;

/// <summary>
/// The inputs of the DeleteTrustProductEntityAssignment operation.
/// </summary>
public sealed record DeleteTrustProductEntityAssignmentRequest
{
    /// <summary>
    /// The unique string that we created to identify the TrustProduct resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string TrustProductSid { get; init; }

    /// <summary>
    /// The unique string that we created to identify the Identity resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BV[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
