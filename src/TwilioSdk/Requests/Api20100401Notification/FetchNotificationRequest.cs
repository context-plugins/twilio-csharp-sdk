using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Notification;

/// <summary>
/// The inputs of the FetchNotification operation.
/// </summary>
public sealed record FetchNotificationRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Notification resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Notification resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^NO[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
