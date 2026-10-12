using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The minimum severity level that will trigger a notification.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FlexInsightsRulesEnumNotifySeverity>))]
public sealed record FlexInsightsRulesEnumNotifySeverity : OpenStringEnum<FlexInsightsRulesEnumNotifySeverity>
{
    private FlexInsightsRulesEnumNotifySeverity(string value) : base(value)
    {
    }

    public static readonly FlexInsightsRulesEnumNotifySeverity Critical = new("Critical");

    public static readonly FlexInsightsRulesEnumNotifySeverity Warning = new("Warning");

    public TResult Match<TResult>(Func<TResult> onCritical, Func<TResult> onWarning, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Critical => onCritical(),
            _ when this == Warning => onWarning(),
            _ => otherwise(Value)
        };

    public void Match(Action onCritical, Action onWarning, Action<string> otherwise)
    {
        if (this == Critical) onCritical();
        else if (this == Warning) onWarning();
        else otherwise(Value);
    }
}
