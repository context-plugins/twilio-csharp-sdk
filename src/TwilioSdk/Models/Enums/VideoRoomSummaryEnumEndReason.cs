using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<VideoRoomSummaryEnumEndReason>))]
public sealed record VideoRoomSummaryEnumEndReason : OpenStringEnum<VideoRoomSummaryEnumEndReason>
{
    private VideoRoomSummaryEnumEndReason(string value) : base(value)
    {
    }

    public static readonly VideoRoomSummaryEnumEndReason RoomEndedViaApi = new("room_ended_via_api");

    public static readonly VideoRoomSummaryEnumEndReason Timeout = new("timeout");

    public TResult Match<TResult>(Func<TResult> onRoomEndedViaApi,
        Func<TResult> onTimeout,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RoomEndedViaApi => onRoomEndedViaApi(),
            _ when this == Timeout => onTimeout(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoomEndedViaApi, Action onTimeout, Action<string> otherwise)
    {
        if (this == RoomEndedViaApi) onRoomEndedViaApi();
        else if (this == Timeout) onTimeout();
        else otherwise(Value);
    }
}
