using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1Notification;

/// <summary>
/// The inputs of the FetchServiceNotification operation.
/// </summary>
public sealed record FetchServiceNotificationRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> the Configuration applies to.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }
}
