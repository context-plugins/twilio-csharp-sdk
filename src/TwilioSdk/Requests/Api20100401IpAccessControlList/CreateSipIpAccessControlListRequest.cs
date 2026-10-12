using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401IpAccessControlList;

/// <summary>
/// The inputs of the CreateSipIpAccessControlList operation.
/// </summary>
public sealed record CreateSipIpAccessControlListRequest
{
    /// <summary>
    /// The unique id of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> responsible for this resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// A human readable descriptive text that describes the IpAccessControlList, up to 255 characters long.
    /// </summary>
    public required string FriendlyName { get; init; }
}
