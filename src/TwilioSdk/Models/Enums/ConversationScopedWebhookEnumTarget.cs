using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The target of this webhook: <c>webhook</c>, <c>studio</c>, <c>trigger</c>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConversationScopedWebhookEnumTarget>))]
public sealed record ConversationScopedWebhookEnumTarget : OpenStringEnum<ConversationScopedWebhookEnumTarget>
{
    private ConversationScopedWebhookEnumTarget(string value) : base(value)
    {
    }

    public static readonly ConversationScopedWebhookEnumTarget Webhook = new("webhook");

    public static readonly ConversationScopedWebhookEnumTarget Trigger = new("trigger");

    public static readonly ConversationScopedWebhookEnumTarget Studio = new("studio");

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
