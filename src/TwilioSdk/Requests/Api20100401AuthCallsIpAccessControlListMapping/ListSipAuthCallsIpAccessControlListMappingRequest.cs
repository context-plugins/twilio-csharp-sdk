using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.Api20100401AuthCallsIpAccessControlListMapping;

/// <summary>
/// The inputs of the ListSipAuthCallsIpAccessControlListMapping operation.
/// </summary>
public sealed record ListSipAuthCallsIpAccessControlListMappingRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the IpAccessControlListMapping resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the SIP domain that contains the resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^SD[0-9a-fA-F]{32}$")]
    public required string DomainSid { get; init; }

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
