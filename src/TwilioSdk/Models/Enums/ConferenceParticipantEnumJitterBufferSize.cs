using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ConferenceParticipantEnumJitterBufferSize>))]
public sealed record ConferenceParticipantEnumJitterBufferSize : OpenStringEnum<ConferenceParticipantEnumJitterBufferSize>
{
    private ConferenceParticipantEnumJitterBufferSize(string value) : base(value)
    {
    }

    public static readonly ConferenceParticipantEnumJitterBufferSize Large = new("large");

    public static readonly ConferenceParticipantEnumJitterBufferSize Small = new("small");

    public static readonly ConferenceParticipantEnumJitterBufferSize Medium = new("medium");

    public static readonly ConferenceParticipantEnumJitterBufferSize Off = new("off");

    public TResult Match<TResult>(Func<TResult> onLarge,
        Func<TResult> onSmall,
        Func<TResult> onMedium,
        Func<TResult> onOff,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Large => onLarge(),
            _ when this == Small => onSmall(),
            _ when this == Medium => onMedium(),
            _ when this == Off => onOff(),
            _ => otherwise(Value)
        };

    public void Match(Action onLarge, Action onSmall, Action onMedium, Action onOff, Action<string> otherwise)
    {
        if (this == Large) onLarge();
        else if (this == Small) onSmall();
        else if (this == Medium) onMedium();
        else if (this == Off) onOff();
        else otherwise(Value);
    }
}
