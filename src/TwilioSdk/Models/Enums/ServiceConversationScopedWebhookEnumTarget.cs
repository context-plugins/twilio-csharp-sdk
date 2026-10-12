using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The target of this webhook: <c>webhook</c>, <c>studio</c>, <c>trigger</c>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceConversationScopedWebhookEnumTarget>))]
public sealed record ServiceConversationScopedWebhookEnumTarget : OpenStringEnum<ServiceConversationScopedWebhookEnumTarget>
{
    private ServiceConversationScopedWebhookEnumTarget(string value) : base(value)
    {
    }

    public static readonly ServiceConversationScopedWebhookEnumTarget Webhook = new("webhook");

    public static readonly ServiceConversationScopedWebhookEnumTarget Trigger = new("trigger");

    public static readonly ServiceConversationScopedWebhookEnumTarget Studio = new("studio");

    public TResult Match<TResult>(Func<TResult> onWebhook,
        Func<TResult> onTrigger,
        Func<TResult> onStudio,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Webhook => onWebhook(),
            _ when this == Trigger => onTrigger(),
            _ when this == Studio => onStudio(),
            _ => otherwise(Value)
        };

    public void Match(Action onWebhook, Action onTrigger, Action onStudio, Action<string> otherwise)
    {
        if (this == Webhook) onWebhook();
        else if (this == Trigger) onTrigger();
        else if (this == Studio) onStudio();
        else otherwise(Value);
    }
}
