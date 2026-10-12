using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ConferenceEnumProcessingState>))]
public sealed record ConferenceEnumProcessingState : OpenStringEnum<ConferenceEnumProcessingState>
{
    private ConferenceEnumProcessingState(string value) : base(value)
    {
    }

    public static readonly ConferenceEnumProcessingState Complete = new("complete");

    public static readonly ConferenceEnumProcessingState InProgress = new("in_progress");

    public static readonly ConferenceEnumProcessingState Timeout = new("timeout");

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
