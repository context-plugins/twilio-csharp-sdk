using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Current state of this conversation. Can be either <c>initializing</c>, <c>active</c>, <c>inactive</c> or <c>closed</c> and defaults to <c>active</c>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceConversationWithParticipantsEnumState>))]
public sealed record ServiceConversationWithParticipantsEnumState : OpenStringEnum<ServiceConversationWithParticipantsEnumState>
{
    private ServiceConversationWithParticipantsEnumState(string value) : base(value)
    {
    }

    public static readonly ServiceConversationWithParticipantsEnumState Initializing = new("initializing");

    public static readonly ServiceConversationWithParticipantsEnumState Inactive = new("inactive");

    public static readonly ServiceConversationWithParticipantsEnumState Active = new("active");

    public static readonly ServiceConversationWithParticipantsEnumState Closed = new("closed");

    public TResult Match<TResult>(Func<TResult> onInitializing,
        Func<TResult> onInactive,
        Func<TResult> onActive,
        Func<TResult> onClosed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initializing => onInitializing(),
            _ when this == Inactive => onInactive(),
            _ when this == Active => onActive(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitializing,
        Action onInactive,
        Action onActive,
        Action onClosed,
        Action<string> otherwise)
    {
        if (this == Initializing) onInitializing();
        else if (this == Inactive) onInactive();
        else if (this == Active) onActive();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
