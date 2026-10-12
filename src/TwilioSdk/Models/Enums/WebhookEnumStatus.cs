using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The webhook status. Default value is <c>enabled</c>. One of: <c>enabled</c> or <c>disabled</c>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WebhookEnumStatus>))]
public sealed record WebhookEnumStatus : OpenStringEnum<WebhookEnumStatus>
{
    private WebhookEnumStatus(string value) : base(value)
    {
    }

    public static readonly WebhookEnumStatus Enabled = new("enabled");

    public static readonly WebhookEnumStatus Disabled = new("disabled");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
