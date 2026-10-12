using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The of the webhook type of the configuration to be deleted
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PortingWebhookConfigurationDeleteEnumWebhookType>))]
public sealed record PortingWebhookConfigurationDeleteEnumWebhookType : OpenStringEnum<PortingWebhookConfigurationDeleteEnumWebhookType>
{
    private PortingWebhookConfigurationDeleteEnumWebhookType(string value) : base(value)
    {
    }

    public static readonly PortingWebhookConfigurationDeleteEnumWebhookType PortIn = new("PORT_IN");

    public static readonly PortingWebhookConfigurationDeleteEnumWebhookType PortOut = new("PORT_OUT");

    public TResult Match<TResult>(Func<TResult> onPortIn, Func<TResult> onPortOut, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PortIn => onPortIn(),
            _ when this == PortOut => onPortOut(),
            _ => otherwise(Value)
        };

    public void Match(Action onPortIn, Action onPortOut, Action<string> otherwise)
    {
        if (this == PortIn) onPortIn();
        else if (this == PortOut) onPortOut();
        else otherwise(Value);
    }
}
