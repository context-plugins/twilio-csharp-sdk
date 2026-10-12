using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Key;

/// <summary>
/// The inputs of the FetchKey operation.
/// </summary>
public sealed record FetchKeyRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Key resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Key resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^SK[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
