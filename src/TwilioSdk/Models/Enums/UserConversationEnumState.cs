using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The current state of this User Conversation. One of <c>inactive</c>, <c>active</c> or <c>closed</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UserConversationEnumState>))]
public sealed record UserConversationEnumState : OpenStringEnum<UserConversationEnumState>
{
    private UserConversationEnumState(string value) : base(value)
    {
    }

    public static readonly UserConversationEnumState Inactive = new("inactive");

    public static readonly UserConversationEnumState Active = new("active");

    public static readonly UserConversationEnumState Closed = new("closed");

    public TResult Match<TResult>(Func<TResult> onInactive,
        Func<TResult> onActive,
        Func<TResult> onClosed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inactive => onInactive(),
            _ when this == Active => onActive(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInactive, Action onActive, Action onClosed, Action<string> otherwise)
    {
        if (this == Inactive) onInactive();
        else if (this == Active) onActive();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
