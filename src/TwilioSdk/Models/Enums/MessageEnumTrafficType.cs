using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MessageEnumTrafficType>))]
public sealed record MessageEnumTrafficType : OpenStringEnum<MessageEnumTrafficType>
{
    private MessageEnumTrafficType(string value) : base(value)
    {
    }

    public static readonly MessageEnumTrafficType Free = new("free");

    public TResult Match<TResult>(Func<TResult> onFree, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Free => onFree(),
            _ => otherwise(Value)
        };

    public void Match(Action onFree, Action<string> otherwise)
    {
        if (this == Free) onFree();
        else otherwise(Value);
    }
}
