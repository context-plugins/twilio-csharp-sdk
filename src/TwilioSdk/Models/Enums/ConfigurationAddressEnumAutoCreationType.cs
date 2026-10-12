using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ConfigurationAddressEnumAutoCreationType>))]
public sealed record ConfigurationAddressEnumAutoCreationType : OpenStringEnum<ConfigurationAddressEnumAutoCreationType>
{
    private ConfigurationAddressEnumAutoCreationType(string value) : base(value)
    {
    }

    public static readonly ConfigurationAddressEnumAutoCreationType Webhook = new("webhook");

    public static readonly ConfigurationAddressEnumAutoCreationType Studio = new("studio");

    public static readonly ConfigurationAddressEnumAutoCreationType Default = new("default");

    public TResult Match<TResult>(Func<TResult> onWebhook,
        Func<TResult> onStudio,
        Func<TResult> onDefault,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Webhook => onWebhook(),
            _ when this == Studio => onStudio(),
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onWebhook, Action onStudio, Action onDefault, Action<string> otherwise)
    {
        if (this == Webhook) onWebhook();
        else if (this == Studio) onStudio();
        else if (this == Default) onDefault();
        else otherwise(Value);
    }
}
