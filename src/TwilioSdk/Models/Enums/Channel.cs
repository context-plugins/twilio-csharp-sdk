using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Shared channel identifier
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Channel>))]
public sealed record Channel : OpenStringEnum<Channel>
{
    private Channel(string value) : base(value)
    {
    }

    public static readonly Channel Whatsapp = new("whatsapp");

    public TResult Match<TResult>(Func<TResult> onWhatsapp, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Whatsapp => onWhatsapp(),
            _ => otherwise(Value)
        };

    public void Match(Action onWhatsapp, Action<string> otherwise)
    {
        if (this == Whatsapp) onWhatsapp();
        else otherwise(Value);
    }
}
