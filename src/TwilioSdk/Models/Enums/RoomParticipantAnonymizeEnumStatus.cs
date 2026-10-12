using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the Participant. Can be: <c>connected</c> or <c>disconnected</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoomParticipantAnonymizeEnumStatus>))]
public sealed record RoomParticipantAnonymizeEnumStatus : OpenStringEnum<RoomParticipantAnonymizeEnumStatus>
{
    private RoomParticipantAnonymizeEnumStatus(string value) : base(value)
    {
    }

    public static readonly RoomParticipantAnonymizeEnumStatus Connected = new("connected");

    public static readonly RoomParticipantAnonymizeEnumStatus Disconnected = new("disconnected");

    public TResult Match<TResult>(Func<TResult> onConnected,
        Func<TResult> onDisconnected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Connected => onConnected(),
            _ when this == Disconnected => onDisconnected(),
            _ => otherwise(Value)
        };

    public void Match(Action onConnected, Action onDisconnected, Action<string> otherwise)
    {
        if (this == Connected) onConnected();
        else if (this == Disconnected) onDisconnected();
        else otherwise(Value);
    }
}
