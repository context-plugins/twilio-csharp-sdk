using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InteractionChannelInviteEnumAction>))]
public sealed record InteractionChannelInviteEnumAction : OpenStringEnum<InteractionChannelInviteEnumAction>
{
    private InteractionChannelInviteEnumAction(string value) : base(value)
    {
    }

    public static readonly InteractionChannelInviteEnumAction Accept = new("accept");

    public static readonly InteractionChannelInviteEnumAction Decline = new("decline");

    public TResult Match<TResult>(Func<TResult> onAccept, Func<TResult> onDecline, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Accept => onAccept(),
            _ when this == Decline => onDecline(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccept, Action onDecline, Action<string> otherwise)
    {
        if (this == Accept) onAccept();
        else if (this == Decline) onDecline();
        else otherwise(Value);
    }
}
