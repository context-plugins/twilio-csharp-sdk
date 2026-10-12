using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Message;

/// <summary>
/// The inputs of the FetchMessage operation.
/// </summary>
public sealed record FetchMessageRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> associated with the Message resource
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the Message resource to be fetched
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^(SM|MM)[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
