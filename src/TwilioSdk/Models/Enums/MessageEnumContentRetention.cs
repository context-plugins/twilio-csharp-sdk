using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Determines if the message content can be stored or redacted based on privacy settings
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessageEnumContentRetention>))]
public sealed record MessageEnumContentRetention : OpenStringEnum<MessageEnumContentRetention>
{
    private MessageEnumContentRetention(string value) : base(value)
    {
    }

    public static readonly MessageEnumContentRetention Retain = new("retain");

    public static readonly MessageEnumContentRetention Discard = new("discard");

    public TResult Match<TResult>(Func<TResult> onRetain, Func<TResult> onDiscard, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Retain => onRetain(),
            _ when this == Discard => onDiscard(),
            _ => otherwise(Value)
        };

    public void Match(Action onRetain, Action onDiscard, Action<string> otherwise)
    {
        if (this == Retain) onRetain();
        else if (this == Discard) onDiscard();
        else otherwise(Value);
    }
}
