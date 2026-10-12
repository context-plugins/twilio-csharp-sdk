using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401AuthCallsIpAccessControlListMapping;

/// <summary>
/// The inputs of the CreateSipAuthCallsIpAccessControlListMapping operation.
/// </summary>
public sealed record CreateSipAuthCallsIpAccessControlListMappingRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that will create the resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the SIP domain that will contain the new resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^SD[0-9a-fA-F]{32}$")]
    public required string DomainSid { get; init; }

    /// <summary>
    /// The SID of the IpAccessControlList resource to map to the SIP domain.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AL[0-9a-fA-F]{32}$")]
    public required string IpAccessControlListSid { get; init; }
}
