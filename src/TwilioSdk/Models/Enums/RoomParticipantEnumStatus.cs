using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the Participant. Can be: <c>connected</c> or <c>disconnected</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoomParticipantEnumStatus>))]
public sealed record RoomParticipantEnumStatus : OpenStringEnum<RoomParticipantEnumStatus>
{
    private RoomParticipantEnumStatus(string value) : base(value)
    {
    }

    public static readonly RoomParticipantEnumStatus Connected = new("connected");

    public static readonly RoomParticipantEnumStatus Disconnected = new("disconnected");

    public static readonly RoomParticipantEnumStatus Reconnecting = new("reconnecting");

    public TResult Match<TResult>(Func<TResult> onConnected,
        Func<TResult> onDisconnected,
        Func<TResult> onReconnecting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Connected => onConnected(),
            _ when this == Disconnected => onDisconnected(),
            _ when this == Reconnecting => onReconnecting(),
            _ => otherwise(Value)
        };

    public void Match(Action onConnected, Action onDisconnected, Action onReconnecting, Action<string> otherwise)
    {
        if (this == Connected) onConnected();
        else if (this == Disconnected) onDisconnected();
        else if (this == Reconnecting) onReconnecting();
        else otherwise(Value);
    }
}
