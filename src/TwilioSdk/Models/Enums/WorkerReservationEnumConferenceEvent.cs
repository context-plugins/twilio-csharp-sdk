using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<WorkerReservationEnumConferenceEvent>))]
public sealed record WorkerReservationEnumConferenceEvent : OpenStringEnum<WorkerReservationEnumConferenceEvent>
{
    private WorkerReservationEnumConferenceEvent(string value) : base(value)
    {
    }

    public static readonly WorkerReservationEnumConferenceEvent Start = new("start");

    public static readonly WorkerReservationEnumConferenceEvent End = new("end");

    public static readonly WorkerReservationEnumConferenceEvent Join = new("join");

    public static readonly WorkerReservationEnumConferenceEvent Leave = new("leave");

    public static readonly WorkerReservationEnumConferenceEvent Mute = new("mute");

    public static readonly WorkerReservationEnumConferenceEvent Hold = new("hold");

    public static readonly WorkerReservationEnumConferenceEvent Speaker = new("speaker");

    public TResult Match<TResult>(Func<TResult> onStart,
        Func<TResult> onEnd,
        Func<TResult> onJoin,
        Func<TResult> onLeave,
        Func<TResult> onMute,
        Func<TResult> onHold,
        Func<TResult> onSpeaker,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Start => onStart(),
            _ when this == End => onEnd(),
            _ when this == Join => onJoin(),
            _ when this == Leave => onLeave(),
            _ when this == Mute => onMute(),
            _ when this == Hold => onHold(),
            _ when this == Speaker => onSpeaker(),
            _ => otherwise(Value)
        };

    public void Match(Action onStart,
        Action onEnd,
        Action onJoin,
        Action onLeave,
        Action onMute,
        Action onHold,
        Action onSpeaker,
        Action<string> otherwise)
    {
        if (this == Start) onStart();
        else if (this == End) onEnd();
        else if (this == Join) onJoin();
        else if (this == Leave) onLeave();
        else if (this == Mute) onMute();
        else if (this == Hold) onHold();
        else if (this == Speaker) onSpeaker();
        else otherwise(Value);
    }
}
