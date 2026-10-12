using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.TrusthubV1CustomerProfilesChannelEndpointAssignment;

/// <summary>
/// The inputs of the ListCustomerProfileChannelEndpointAssignment operation.
/// </summary>
public sealed record ListCustomerProfileChannelEndpointAssignmentRequest
{
    /// <summary>
    /// The unique string that we created to identify the CustomerProfile resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string CustomerProfileSid { get; init; }

    /// <summary>
    /// The SID of an channel endpoint
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^[a-zA-Z]{2}[0-9a-fA-F]{32}$")]
    public string? ChannelEndpointSid { get; init; }

    /// <summary>
    /// comma separated list of channel endpoint sids
    /// </summary>
    public string? ChannelEndpointSids { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 1000.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public long? PageSize { get; init; }

    /// <summary>
    /// The page index. This value is simply for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token. This is provided by the API.
    /// </summary>
    public string? PageToken { get; init; }
}
