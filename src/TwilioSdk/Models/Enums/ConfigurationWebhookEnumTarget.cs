using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The routing target of the webhook. Can be ordinary or route internally to Flex
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfigurationWebhookEnumTarget>))]
public sealed record ConfigurationWebhookEnumTarget : OpenStringEnum<ConfigurationWebhookEnumTarget>
{
    private ConfigurationWebhookEnumTarget(string value) : base(value)
    {
    }

    public static readonly ConfigurationWebhookEnumTarget Webhook = new("webhook");

    public static readonly ConfigurationWebhookEnumTarget Flex = new("flex");

    public TResult Match<TResult>(Func<TResult> onWebhook, Func<TResult> onFlex, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Webhook => onWebhook(),
            _ when this == Flex => onFlex(),
            _ => otherwise(Value)
        };

    public void Match(Action onWebhook, Action onFlex, Action<string> otherwise)
    {
        if (this == Webhook) onWebhook();
        else if (this == Flex) onFlex();
        else otherwise(Value);
    }
}
