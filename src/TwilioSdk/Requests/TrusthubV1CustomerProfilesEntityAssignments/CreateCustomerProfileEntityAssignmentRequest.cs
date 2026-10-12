using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TrusthubV1CustomerProfilesEntityAssignments;

/// <summary>
/// The inputs of the CreateCustomerProfileEntityAssignment operation.
/// </summary>
public sealed record CreateCustomerProfileEntityAssignmentRequest
{
    /// <summary>
    /// The unique string that we created to identify the CustomerProfile resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string CustomerProfileSid { get; init; }

    /// <summary>
    /// The SID of an object bag that holds information of the different items.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^[a-zA-Z]{2}[0-9a-fA-F]{32}$")]
    public required string ObjectSid { get; init; }
}
