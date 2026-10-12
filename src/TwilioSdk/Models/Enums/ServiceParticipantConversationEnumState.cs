using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The current state of this User Conversation. One of <c>inactive</c>, <c>active</c> or <c>closed</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceParticipantConversationEnumState>))]
public sealed record ServiceParticipantConversationEnumState : OpenStringEnum<ServiceParticipantConversationEnumState>
{
    private ServiceParticipantConversationEnumState(string value) : base(value)
    {
    }

    public static readonly ServiceParticipantConversationEnumState Inactive = new("inactive");

    public static readonly ServiceParticipantConversationEnumState Active = new("active");

    public static readonly ServiceParticipantConversationEnumState Closed = new("closed");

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
