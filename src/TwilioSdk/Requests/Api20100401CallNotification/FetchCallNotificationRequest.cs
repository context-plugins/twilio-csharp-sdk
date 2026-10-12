using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401CallNotification;

/// <summary>
/// The inputs of the FetchCallNotification operation.
/// </summary>
public sealed record FetchCallNotificationRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Call Notification resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The <see href="https://www.twilio.com/docs/voice/api/call-resource">Call</see> SID of the Call Notification resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string CallSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Call Notification resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^NO[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
