using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status31>))]
public sealed record Status31 : OpenStringEnum<Status31>
{
    private Status31(string value) : base(value)
    {
    }

    public static readonly Status31 Active = new("ACTIVE");

    public static readonly Status31 Inactive = new("INACTIVE");

    public static readonly Status31 Closed = new("CLOSED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<TResult> onClosed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action onClosed, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
