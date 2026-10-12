using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TrusthubV1CustomerProfilesEntityAssignments;

/// <summary>
/// The inputs of the DeleteCustomerProfileEntityAssignment operation.
/// </summary>
public sealed record DeleteCustomerProfileEntityAssignmentRequest
{
    /// <summary>
    /// The unique string that we created to identify the CustomerProfile resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string CustomerProfileSid { get; init; }

    /// <summary>
    /// The unique string that we created to identify the Identity resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BV[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
