using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TrusthubV1CustomerProfilesChannelEndpointAssignment;

/// <summary>
/// The inputs of the CreateCustomerProfileChannelEndpointAssignment operation.
/// </summary>
public sealed record CreateCustomerProfileChannelEndpointAssignmentRequest
{
    /// <summary>
    /// The unique string that we created to identify the CustomerProfile resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string CustomerProfileSid { get; init; }

    /// <summary>
    /// The type of channel endpoint. eg: phone-number
    /// </summary>
    public required string ChannelEndpointType { get; init; }

    /// <summary>
    /// The SID of an channel endpoint
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^[a-zA-Z]{2}[0-9a-fA-F]{32}$")]
    public required string ChannelEndpointSid { get; init; }
}
