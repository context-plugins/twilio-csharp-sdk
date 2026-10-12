using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401SipIpAddress;

/// <summary>
/// The inputs of the UpdateSipIpAddress operation.
/// </summary>
public sealed record UpdateSipIpAddressRequest
{
    /// <summary>
    /// The unique id of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> responsible for this resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The IpAccessControlList Sid that identifies the IpAddress resources to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AL[0-9a-fA-F]{32}$")]
    public required string IpAccessControlListSid { get; init; }

    /// <summary>
    /// A 34 character string that identifies the IpAddress resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IP[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// An IP address in dotted decimal notation from which you want to accept traffic. Any SIP requests from this IP address will be allowed by Twilio. IPv4 only supported today.
    /// </summary>
    public string? IpAddress { get; init; }

    /// <summary>
    /// A human readable descriptive text for this resource, up to 255 characters long.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// An integer representing the length of the CIDR prefix to use with this IP address when accepting traffic. By default the entire IP address is used.
    /// </summary>
    public int? CidrPrefixLength { get; init; }
}
