using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ConferenceParticipantEnumProcessingState>))]
public sealed record ConferenceParticipantEnumProcessingState : OpenStringEnum<ConferenceParticipantEnumProcessingState>
{
    private ConferenceParticipantEnumProcessingState(string value) : base(value)
    {
    }

    public static readonly ConferenceParticipantEnumProcessingState Complete = new("complete");

    public static readonly ConferenceParticipantEnumProcessingState InProgress = new("in_progress");

    public static readonly ConferenceParticipantEnumProcessingState Timeout = new("timeout");

    public TResult Match<TResult>(Func<TResult> onComplete,
        Func<TResult> onInProgress,
        Func<TResult> onTimeout,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Complete => onComplete(),
            _ when this == InProgress => onInProgress(),
            _ when this == Timeout => onTimeout(),
            _ => otherwise(Value)
        };

    public void Match(Action onComplete, Action onInProgress, Action onTimeout, Action<string> otherwise)
    {
        if (this == Complete) onComplete();
        else if (this == InProgress) onInProgress();
        else if (this == Timeout) onTimeout();
        else otherwise(Value);
    }
}
