using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401SipIpAddress;

/// <summary>
/// The inputs of the DeleteSipIpAddress operation.
/// </summary>
public sealed record DeleteSipIpAddressRequest
{
    /// <summary>
    /// The unique id of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> responsible for this resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The IpAccessControlList Sid that identifies the IpAddress resources to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AL[0-9a-fA-F]{32}$")]
    public required string IpAccessControlListSid { get; init; }

    /// <summary>
    /// A 34 character string that uniquely identifies the resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IP[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
