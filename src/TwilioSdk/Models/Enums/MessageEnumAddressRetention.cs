using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Determines if the address can be stored or obfuscated based on privacy settings
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessageEnumAddressRetention>))]
public sealed record MessageEnumAddressRetention : OpenStringEnum<MessageEnumAddressRetention>
{
    private MessageEnumAddressRetention(string value) : base(value)
    {
    }

    public static readonly MessageEnumAddressRetention Retain = new("retain");

    public static readonly MessageEnumAddressRetention Obfuscate = new("obfuscate");

    public TResult Match<TResult>(Func<TResult> onRetain, Func<TResult> onObfuscate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Retain => onRetain(),
            _ when this == Obfuscate => onObfuscate(),
            _ => otherwise(Value)
        };

    public void Match(Action onRetain, Action onObfuscate, Action<string> otherwise)
    {
        if (this == Retain) onRetain();
        else if (this == Obfuscate) onObfuscate();
        else otherwise(Value);
    }
}
