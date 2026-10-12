using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Purpose of SMS messages
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessagePurpose>))]
public sealed record MessagePurpose : OpenStringEnum<MessagePurpose>
{
    private MessagePurpose(string value) : base(value)
    {
    }

    public static readonly MessagePurpose Transactional = new("TRANSACTIONAL");

    public static readonly MessagePurpose Promotional = new("PROMOTIONAL");

    public TResult Match<TResult>(Func<TResult> onTransactional,
        Func<TResult> onPromotional,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Transactional => onTransactional(),
            _ when this == Promotional => onPromotional(),
            _ => otherwise(Value)
        };

    public void Match(Action onTransactional, Action onPromotional, Action<string> otherwise)
    {
        if (this == Transactional) onTransactional();
        else if (this == Promotional) onPromotional();
        else otherwise(Value);
    }
}
