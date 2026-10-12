using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status - one of <c>stopped</c>, <c>in-flight</c>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RealtimeTranscriptionEnumStatus>))]
public sealed record RealtimeTranscriptionEnumStatus : OpenStringEnum<RealtimeTranscriptionEnumStatus>
{
    private RealtimeTranscriptionEnumStatus(string value) : base(value)
    {
    }

    public static readonly RealtimeTranscriptionEnumStatus InProgress = new("in-progress");

    public static readonly RealtimeTranscriptionEnumStatus Stopped = new("stopped");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onStopped, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
