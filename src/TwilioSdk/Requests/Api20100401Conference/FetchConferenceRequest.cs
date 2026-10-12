using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Conference;

/// <summary>
/// The inputs of the FetchConference operation.
/// </summary>
public sealed record FetchConferenceRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Conference resource(s) to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Conference resource to fetch
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CF[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
