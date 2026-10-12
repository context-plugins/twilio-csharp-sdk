using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the participant's call in a session. Can be: <c>queued</c>, <c>connecting</c>, <c>ringing</c>, <c>connected</c>, <c>complete</c>, or <c>failed</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParticipantEnumStatus>))]
public sealed record ParticipantEnumStatus : OpenStringEnum<ParticipantEnumStatus>
{
    private ParticipantEnumStatus(string value) : base(value)
    {
    }

    public static readonly ParticipantEnumStatus Queued = new("queued");

    public static readonly ParticipantEnumStatus Connecting = new("connecting");

    public static readonly ParticipantEnumStatus Ringing = new("ringing");

    public static readonly ParticipantEnumStatus Connected = new("connected");

    public static readonly ParticipantEnumStatus Complete = new("complete");

    public static readonly ParticipantEnumStatus Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onConnecting,
        Func<TResult> onRinging,
        Func<TResult> onConnected,
        Func<TResult> onComplete,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Connecting => onConnecting(),
            _ when this == Ringing => onRinging(),
            _ when this == Connected => onConnected(),
            _ when this == Complete => onComplete(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued,
        Action onConnecting,
        Action onRinging,
        Action onConnected,
        Action onComplete,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Connecting) onConnecting();
        else if (this == Ringing) onRinging();
        else if (this == Connected) onConnected();
        else if (this == Complete) onComplete();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
