using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InteractionChannelAppEnumStatus>))]
public sealed record InteractionChannelAppEnumStatus : OpenStringEnum<InteractionChannelAppEnumStatus>
{
    private InteractionChannelAppEnumStatus(string value) : base(value)
    {
    }

    public static readonly InteractionChannelAppEnumStatus Adding = new("adding");

    public static readonly InteractionChannelAppEnumStatus Active = new("active");

    public static readonly InteractionChannelAppEnumStatus Pausing = new("pausing");

    public static readonly InteractionChannelAppEnumStatus Paused = new("paused");

    public static readonly InteractionChannelAppEnumStatus Resuming = new("resuming");

    public static readonly InteractionChannelAppEnumStatus Removing = new("removing");

    public static readonly InteractionChannelAppEnumStatus Removed = new("removed");

    public static readonly InteractionChannelAppEnumStatus Errored = new("errored");

    public TResult Match<TResult>(Func<TResult> onAdding,
        Func<TResult> onActive,
        Func<TResult> onPausing,
        Func<TResult> onPaused,
        Func<TResult> onResuming,
        Func<TResult> onRemoving,
        Func<TResult> onRemoved,
        Func<TResult> onErrored,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Adding => onAdding(),
            _ when this == Active => onActive(),
            _ when this == Pausing => onPausing(),
            _ when this == Paused => onPaused(),
            _ when this == Resuming => onResuming(),
            _ when this == Removing => onRemoving(),
            _ when this == Removed => onRemoved(),
            _ when this == Errored => onErrored(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdding,
        Action onActive,
        Action onPausing,
        Action onPaused,
        Action onResuming,
        Action onRemoving,
        Action onRemoved,
        Action onErrored,
        Action<string> otherwise)
    {
        if (this == Adding) onAdding();
        else if (this == Active) onActive();
        else if (this == Pausing) onPausing();
        else if (this == Paused) onPaused();
        else if (this == Resuming) onResuming();
        else if (this == Removing) onRemoving();
        else if (this == Removed) onRemoved();
        else if (this == Errored) onErrored();
        else otherwise(Value);
    }
}
