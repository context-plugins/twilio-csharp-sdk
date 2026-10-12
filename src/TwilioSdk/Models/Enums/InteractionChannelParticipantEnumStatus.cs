using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InteractionChannelParticipantEnumStatus>))]
public sealed record InteractionChannelParticipantEnumStatus : OpenStringEnum<InteractionChannelParticipantEnumStatus>
{
    private InteractionChannelParticipantEnumStatus(string value) : base(value)
    {
    }

    public static readonly InteractionChannelParticipantEnumStatus Closed = new("closed");

    public static readonly InteractionChannelParticipantEnumStatus Wrapup = new("wrapup");

    public TResult Match<TResult>(Func<TResult> onClosed, Func<TResult> onWrapup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Closed => onClosed(),
            _ when this == Wrapup => onWrapup(),
            _ => otherwise(Value)
        };

    public void Match(Action onClosed, Action onWrapup, Action<string> otherwise)
    {
        if (this == Closed) onClosed();
        else if (this == Wrapup) onWrapup();
        else otherwise(Value);
    }
}
