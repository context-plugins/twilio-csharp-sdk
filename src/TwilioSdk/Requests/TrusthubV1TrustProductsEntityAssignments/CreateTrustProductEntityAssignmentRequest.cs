using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TrusthubV1TrustProductsEntityAssignments;

/// <summary>
/// The inputs of the CreateTrustProductEntityAssignment operation.
/// </summary>
public sealed record CreateTrustProductEntityAssignmentRequest
{
    /// <summary>
    /// The unique string that we created to identify the TrustProduct resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string TrustProductSid { get; init; }

    /// <summary>
    /// The SID of an object bag that holds information of the different items.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^[a-zA-Z]{2}[0-9a-fA-F]{32}$")]
    public required string ObjectSid { get; init; }
}
