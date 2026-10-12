using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InteractionChannelEnumUpdateChannelStatus>))]
public sealed record InteractionChannelEnumUpdateChannelStatus : OpenStringEnum<InteractionChannelEnumUpdateChannelStatus>
{
    private InteractionChannelEnumUpdateChannelStatus(string value) : base(value)
    {
    }

    public static readonly InteractionChannelEnumUpdateChannelStatus Closed = new("closed");

    public static readonly InteractionChannelEnumUpdateChannelStatus Inactive = new("inactive");

    public TResult Match<TResult>(Func<TResult> onClosed, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Closed => onClosed(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onClosed, Action onInactive, Action<string> otherwise)
    {
        if (this == Closed) onClosed();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
