using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<VideoRoomSummaryEnumProcessingState>))]
public sealed record VideoRoomSummaryEnumProcessingState : OpenStringEnum<VideoRoomSummaryEnumProcessingState>
{
    private VideoRoomSummaryEnumProcessingState(string value) : base(value)
    {
    }

    public static readonly VideoRoomSummaryEnumProcessingState Complete = new("complete");

    public static readonly VideoRoomSummaryEnumProcessingState InProgress = new("in_progress");

    public static readonly VideoRoomSummaryEnumProcessingState Timeout = new("timeout");

    public static readonly VideoRoomSummaryEnumProcessingState NotStarted = new("not_started");

    public TResult Match<TResult>(Func<TResult> onComplete,
        Func<TResult> onInProgress,
        Func<TResult> onTimeout,
        Func<TResult> onNotStarted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Complete => onComplete(),
            _ when this == InProgress => onInProgress(),
            _ when this == Timeout => onTimeout(),
            _ when this == NotStarted => onNotStarted(),
            _ => otherwise(Value)
        };

    public void Match(Action onComplete,
        Action onInProgress,
        Action onTimeout,
        Action onNotStarted,
        Action<string> otherwise)
    {
        if (this == Complete) onComplete();
        else if (this == InProgress) onInProgress();
        else if (this == Timeout) onTimeout();
        else if (this == NotStarted) onNotStarted();
        else otherwise(Value);
    }
}
