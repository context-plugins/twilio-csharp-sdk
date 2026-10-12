using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// End status of the call wrap up event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EndStatus>))]
public sealed record EndStatus : OpenStringEnum<EndStatus>
{
    private EndStatus(string value) : base(value)
    {
    }

    public static readonly EndStatus Unknown = new("unknown");

    public static readonly EndStatus Failure = new("failure");

    public static readonly EndStatus Ended = new("ended");

    public static readonly EndStatus HungUp = new("hung_up");

    public TResult Match<TResult>(Func<TResult> onUnknown,
        Func<TResult> onFailure,
        Func<TResult> onEnded,
        Func<TResult> onHungUp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unknown => onUnknown(),
            _ when this == Failure => onFailure(),
            _ when this == Ended => onEnded(),
            _ when this == HungUp => onHungUp(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknown, Action onFailure, Action onEnded, Action onHungUp, Action<string> otherwise)
    {
        if (this == Unknown) onUnknown();
        else if (this == Failure) onFailure();
        else if (this == Ended) onEnded();
        else if (this == HungUp) onHungUp();
        else otherwise(Value);
    }
}
