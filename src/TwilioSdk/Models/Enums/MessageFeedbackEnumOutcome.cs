using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Reported outcome indicating whether there is confirmation that the Message recipient performed a tracked user action. Can be: <c>unconfirmed</c> or <c>confirmed</c>. For more details see <see href="https://www.twilio.com/docs/messaging/guides/send-message-feedback-to-twilio">How to Optimize Message Deliverability with Message Feedback</see>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessageFeedbackEnumOutcome>))]
public sealed record MessageFeedbackEnumOutcome : OpenStringEnum<MessageFeedbackEnumOutcome>
{
    private MessageFeedbackEnumOutcome(string value) : base(value)
    {
    }

    public static readonly MessageFeedbackEnumOutcome Confirmed = new("confirmed");

    public static readonly MessageFeedbackEnumOutcome Unconfirmed = new("unconfirmed");

    public TResult Match<TResult>(Func<TResult> onConfirmed,
        Func<TResult> onUnconfirmed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Confirmed => onConfirmed(),
            _ when this == Unconfirmed => onUnconfirmed(),
            _ => otherwise(Value)
        };

    public void Match(Action onConfirmed, Action onUnconfirmed, Action<string> otherwise)
    {
        if (this == Confirmed) onConfirmed();
        else if (this == Unconfirmed) onUnconfirmed();
        else otherwise(Value);
    }
}
