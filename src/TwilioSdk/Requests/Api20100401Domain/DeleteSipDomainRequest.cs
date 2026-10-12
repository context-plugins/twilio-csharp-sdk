using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Domain;

/// <summary>
/// The inputs of the DeleteSipDomain operation.
/// </summary>
public sealed record DeleteSipDomainRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the SipDomain resources to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the SipDomain resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^SD[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
