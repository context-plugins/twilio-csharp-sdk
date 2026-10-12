using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the transcriptions resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoomTranscriptionsEnumStatus>))]
public sealed record RoomTranscriptionsEnumStatus : OpenStringEnum<RoomTranscriptionsEnumStatus>
{
    private RoomTranscriptionsEnumStatus(string value) : base(value)
    {
    }

    public static readonly RoomTranscriptionsEnumStatus Started = new("started");

    public static readonly RoomTranscriptionsEnumStatus Stopped = new("stopped");

    public static readonly RoomTranscriptionsEnumStatus Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onStarted,
        Func<TResult> onStopped,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Started => onStarted(),
            _ when this == Stopped => onStopped(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onStarted, Action onStopped, Action onFailed, Action<string> otherwise)
    {
        if (this == Started) onStarted();
        else if (this == Stopped) onStopped();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
