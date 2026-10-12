using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of this channel.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InteractionChannelEnumStatus>))]
public sealed record InteractionChannelEnumStatus : OpenStringEnum<InteractionChannelEnumStatus>
{
    private InteractionChannelEnumStatus(string value) : base(value)
    {
    }

    public static readonly InteractionChannelEnumStatus Closed = new("closed");

    public static readonly InteractionChannelEnumStatus Wrapup = new("wrapup");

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
