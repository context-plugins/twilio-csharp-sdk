using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of this account. Usually <c>active</c>, but can be <c>suspended</c> or <c>closed</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccountEnumStatus>))]
public sealed record AccountEnumStatus : OpenStringEnum<AccountEnumStatus>
{
    private AccountEnumStatus(string value) : base(value)
    {
    }

    public static readonly AccountEnumStatus Active = new("active");

    public static readonly AccountEnumStatus Suspended = new("suspended");

    public static readonly AccountEnumStatus Closed = new("closed");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onSuspended,
        Func<TResult> onClosed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Suspended => onSuspended(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onSuspended, Action onClosed, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Suspended) onSuspended();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
