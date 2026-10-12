using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Address;

/// <summary>
/// The inputs of the DeleteAddress operation.
/// </summary>
public sealed record DeleteAddressRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that is responsible for the Address resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Address resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AD[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
