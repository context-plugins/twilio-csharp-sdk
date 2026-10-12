using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<WebChannelEnumChatStatus>))]
public sealed record WebChannelEnumChatStatus : OpenStringEnum<WebChannelEnumChatStatus>
{
    private WebChannelEnumChatStatus(string value) : base(value)
    {
    }

    public static readonly WebChannelEnumChatStatus Inactive = new("inactive");

    public TResult Match<TResult>(Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onInactive, Action<string> otherwise)
    {
        if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
