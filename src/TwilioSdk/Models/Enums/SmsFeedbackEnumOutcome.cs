using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SmsFeedbackEnumOutcome>))]
public sealed record SmsFeedbackEnumOutcome : OpenStringEnum<SmsFeedbackEnumOutcome>
{
    private SmsFeedbackEnumOutcome(string value) : base(value)
    {
    }

    public static readonly SmsFeedbackEnumOutcome Confirmed = new("confirmed");

    public static readonly SmsFeedbackEnumOutcome Unconfirmed = new("unconfirmed");

    public static readonly SmsFeedbackEnumOutcome Received = new("received");

    public static readonly SmsFeedbackEnumOutcome NotReceived = new("not-received");

    public static readonly SmsFeedbackEnumOutcome Delayed = new("delayed");

    public TResult Match<TResult>(Func<TResult> onConfirmed,
        Func<TResult> onUnconfirmed,
        Func<TResult> onReceived,
        Func<TResult> onNotReceived,
        Func<TResult> onDelayed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Confirmed => onConfirmed(),
            _ when this == Unconfirmed => onUnconfirmed(),
            _ when this == Received => onReceived(),
            _ when this == NotReceived => onNotReceived(),
            _ when this == Delayed => onDelayed(),
            _ => otherwise(Value)
        };

    public void Match(Action onConfirmed,
        Action onUnconfirmed,
        Action onReceived,
        Action onNotReceived,
        Action onDelayed,
        Action<string> otherwise)
    {
        if (this == Confirmed) onConfirmed();
        else if (this == Unconfirmed) onUnconfirmed();
        else if (this == Received) onReceived();
        else if (this == NotReceived) onNotReceived();
        else if (this == Delayed) onDelayed();
        else otherwise(Value);
    }
}
