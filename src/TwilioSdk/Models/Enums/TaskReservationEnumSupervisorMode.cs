using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TaskReservationEnumSupervisorMode>))]
public sealed record TaskReservationEnumSupervisorMode : OpenStringEnum<TaskReservationEnumSupervisorMode>
{
    private TaskReservationEnumSupervisorMode(string value) : base(value)
    {
    }

    public static readonly TaskReservationEnumSupervisorMode Monitor = new("monitor");

    public static readonly TaskReservationEnumSupervisorMode Whisper = new("whisper");

    public static readonly TaskReservationEnumSupervisorMode Barge = new("barge");

    public TResult Match<TResult>(Func<TResult> onMonitor,
        Func<TResult> onWhisper,
        Func<TResult> onBarge,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Monitor => onMonitor(),
            _ when this == Whisper => onWhisper(),
            _ when this == Barge => onBarge(),
            _ => otherwise(Value)
        };

    public void Match(Action onMonitor, Action onWhisper, Action onBarge, Action<string> otherwise)
    {
        if (this == Monitor) onMonitor();
        else if (this == Whisper) onWhisper();
        else if (this == Barge) onBarge();
        else otherwise(Value);
    }
}
