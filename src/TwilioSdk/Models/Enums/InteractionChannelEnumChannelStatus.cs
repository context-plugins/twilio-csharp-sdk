using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of this channel.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InteractionChannelEnumChannelStatus>))]
public sealed record InteractionChannelEnumChannelStatus : OpenStringEnum<InteractionChannelEnumChannelStatus>
{
    private InteractionChannelEnumChannelStatus(string value) : base(value)
    {
    }

    public static readonly InteractionChannelEnumChannelStatus Setup = new("setup");

    public static readonly InteractionChannelEnumChannelStatus Active = new("active");

    public static readonly InteractionChannelEnumChannelStatus Failed = new("failed");

    public static readonly InteractionChannelEnumChannelStatus Closed = new("closed");

    public static readonly InteractionChannelEnumChannelStatus Inactive = new("inactive");

    public static readonly InteractionChannelEnumChannelStatus Pause = new("pause");

    public static readonly InteractionChannelEnumChannelStatus Transfer = new("transfer");

    public TResult Match<TResult>(Func<TResult> onSetup,
        Func<TResult> onActive,
        Func<TResult> onFailed,
        Func<TResult> onClosed,
        Func<TResult> onInactive,
        Func<TResult> onPause,
        Func<TResult> onTransfer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Setup => onSetup(),
            _ when this == Active => onActive(),
            _ when this == Failed => onFailed(),
            _ when this == Closed => onClosed(),
            _ when this == Inactive => onInactive(),
            _ when this == Pause => onPause(),
            _ when this == Transfer => onTransfer(),
            _ => otherwise(Value)
        };

    public void Match(Action onSetup,
        Action onActive,
        Action onFailed,
        Action onClosed,
        Action onInactive,
        Action onPause,
        Action onTransfer,
        Action<string> otherwise)
    {
        if (this == Setup) onSetup();
        else if (this == Active) onActive();
        else if (this == Failed) onFailed();
        else if (this == Closed) onClosed();
        else if (this == Inactive) onInactive();
        else if (this == Pause) onPause();
        else if (this == Transfer) onTransfer();
        else otherwise(Value);
    }
}
