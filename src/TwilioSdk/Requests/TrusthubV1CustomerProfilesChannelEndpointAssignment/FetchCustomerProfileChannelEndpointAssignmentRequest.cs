using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TrusthubV1CustomerProfilesChannelEndpointAssignment;

/// <summary>
/// The inputs of the FetchCustomerProfileChannelEndpointAssignment operation.
/// </summary>
public sealed record FetchCustomerProfileChannelEndpointAssignmentRequest
{
    /// <summary>
    /// The unique string that we created to identify the CustomerProfile resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string CustomerProfileSid { get; init; }

    /// <summary>
    /// The unique string that we created to identify the resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RA[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
