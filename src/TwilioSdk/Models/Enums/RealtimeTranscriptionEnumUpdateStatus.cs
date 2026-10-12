using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RealtimeTranscriptionEnumUpdateStatus>))]
public sealed record RealtimeTranscriptionEnumUpdateStatus : OpenStringEnum<RealtimeTranscriptionEnumUpdateStatus>
{
    private RealtimeTranscriptionEnumUpdateStatus(string value) : base(value)
    {
    }

    public static readonly RealtimeTranscriptionEnumUpdateStatus Stopped = new("stopped");

    public TResult Match<TResult>(Func<TResult> onStopped, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onStopped, Action<string> otherwise)
    {
        if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
