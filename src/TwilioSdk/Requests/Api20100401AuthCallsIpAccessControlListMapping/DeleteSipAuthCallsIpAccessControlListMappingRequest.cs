using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401AuthCallsIpAccessControlListMapping;

/// <summary>
/// The inputs of the DeleteSipAuthCallsIpAccessControlListMapping operation.
/// </summary>
public sealed record DeleteSipAuthCallsIpAccessControlListMappingRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the IpAccessControlListMapping resources to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the SIP domain that contains the resources to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^SD[0-9a-fA-F]{32}$")]
    public required string DomainSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the IpAccessControlListMapping resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AL[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
