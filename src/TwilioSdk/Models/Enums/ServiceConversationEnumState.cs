using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Current state of this conversation. Can be either <c>initializing</c>, <c>active</c>, <c>inactive</c> or <c>closed</c> and defaults to <c>active</c>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceConversationEnumState>))]
public sealed record ServiceConversationEnumState : OpenStringEnum<ServiceConversationEnumState>
{
    private ServiceConversationEnumState(string value) : base(value)
    {
    }

    public static readonly ServiceConversationEnumState Inactive = new("inactive");

    public static readonly ServiceConversationEnumState Active = new("active");

    public static readonly ServiceConversationEnumState Closed = new("closed");

    public static readonly ServiceConversationEnumState Initializing = new("initializing");

    public TResult Match<TResult>(Func<TResult> onInactive,
        Func<TResult> onActive,
        Func<TResult> onClosed,
        Func<TResult> onInitializing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inactive => onInactive(),
            _ when this == Active => onActive(),
            _ when this == Closed => onClosed(),
            _ when this == Initializing => onInitializing(),
            _ => otherwise(Value)
        };

    public void Match(Action onInactive,
        Action onActive,
        Action onClosed,
        Action onInitializing,
        Action<string> otherwise)
    {
        if (this == Inactive) onInactive();
        else if (this == Active) onActive();
        else if (this == Closed) onClosed();
        else if (this == Initializing) onInitializing();
        else otherwise(Value);
    }
}
