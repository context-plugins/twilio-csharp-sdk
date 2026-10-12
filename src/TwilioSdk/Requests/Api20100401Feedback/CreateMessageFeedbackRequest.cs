using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Feedback;

/// <summary>
/// The inputs of the CreateMessageFeedback operation.
/// </summary>
public sealed record CreateMessageFeedbackRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> associated with the Message resource for which to create MessageFeedback.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the Message resource for which to create MessageFeedback.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^(SM|MM)[0-9a-fA-F]{32}$")]
    public required string MessageSid { get; init; }

    /// <summary>
    /// Reported outcome indicating whether there is confirmation that the Message recipient performed a tracked user action. Can be: <c>unconfirmed</c> or <c>confirmed</c>. For more details see <see href="https://www.twilio.com/docs/messaging/guides/send-message-feedback-to-twilio">How to Optimize Message Deliverability with Message Feedback</see>.
    /// </summary>
    public MessageFeedbackEnumOutcome? Outcome { get; init; }
}
