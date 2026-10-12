using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FlexMeetingCallbackEventsEnumWebhookType>))]
public sealed record FlexMeetingCallbackEventsEnumWebhookType : OpenStringEnum<FlexMeetingCallbackEventsEnumWebhookType>
{
    private FlexMeetingCallbackEventsEnumWebhookType(string value) : base(value)
    {
    }

    public static readonly FlexMeetingCallbackEventsEnumWebhookType Global = new("global");

    public static readonly FlexMeetingCallbackEventsEnumWebhookType Interaction = new("interaction");

    public TResult Match<TResult>(Func<TResult> onGlobal,
        Func<TResult> onInteraction,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Global => onGlobal(),
            _ when this == Interaction => onInteraction(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobal, Action onInteraction, Action<string> otherwise)
    {
        if (this == Global) onGlobal();
        else if (this == Interaction) onInteraction();
        else otherwise(Value);
    }
}
