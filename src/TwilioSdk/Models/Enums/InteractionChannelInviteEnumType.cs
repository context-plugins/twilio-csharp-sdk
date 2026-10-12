using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InteractionChannelInviteEnumType>))]
public sealed record InteractionChannelInviteEnumType : OpenStringEnum<InteractionChannelInviteEnumType>
{
    private InteractionChannelInviteEnumType(string value) : base(value)
    {
    }

    public static readonly InteractionChannelInviteEnumType Taskrouter = new("taskrouter");

    public TResult Match<TResult>(Func<TResult> onTaskrouter, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Taskrouter => onTaskrouter(),
            _ => otherwise(Value)
        };

    public void Match(Action onTaskrouter, Action<string> otherwise)
    {
        if (this == Taskrouter) onTaskrouter();
        else otherwise(Value);
    }
}
