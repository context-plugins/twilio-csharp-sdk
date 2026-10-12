using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<VideoRoomSummaryEnumRoomStatus>))]
public sealed record VideoRoomSummaryEnumRoomStatus : OpenStringEnum<VideoRoomSummaryEnumRoomStatus>
{
    private VideoRoomSummaryEnumRoomStatus(string value) : base(value)
    {
    }

    public static readonly VideoRoomSummaryEnumRoomStatus InProgress = new("in_progress");

    public static readonly VideoRoomSummaryEnumRoomStatus Completed = new("completed");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onCompleted, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
