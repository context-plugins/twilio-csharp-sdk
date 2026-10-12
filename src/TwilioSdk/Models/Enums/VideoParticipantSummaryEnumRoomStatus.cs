using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<VideoParticipantSummaryEnumRoomStatus>))]
public sealed record VideoParticipantSummaryEnumRoomStatus : OpenStringEnum<VideoParticipantSummaryEnumRoomStatus>
{
    private VideoParticipantSummaryEnumRoomStatus(string value) : base(value)
    {
    }

    public static readonly VideoParticipantSummaryEnumRoomStatus InProgress = new("in_progress");

    public static readonly VideoParticipantSummaryEnumRoomStatus Connected = new("connected");

    public static readonly VideoParticipantSummaryEnumRoomStatus Completed = new("completed");

    public static readonly VideoParticipantSummaryEnumRoomStatus Disconnected = new("disconnected");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onConnected,
        Func<TResult> onCompleted,
        Func<TResult> onDisconnected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Connected => onConnected(),
            _ when this == Completed => onCompleted(),
            _ when this == Disconnected => onDisconnected(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onConnected,
        Action onCompleted,
        Action onDisconnected,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Connected) onConnected();
        else if (this == Completed) onCompleted();
        else if (this == Disconnected) onDisconnected();
        else otherwise(Value);
    }
}
