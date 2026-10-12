using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Include this parameter with a value of <c>disable</c> to skip any kind of risk check on the respective message request., Risk_check overrides Fraud Prevention measures like Fraud Guard, Geo Permissions etc per verification attempt basis, allowing Verify to block traffic considered fraudulent if enabled or bypass active protections if disabled. Can be: <c>enable</c>(default) or <c>disable</c>. For SMS channel only.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessageEnumRiskCheck>))]
public sealed record MessageEnumRiskCheck : OpenStringEnum<MessageEnumRiskCheck>
{
    private MessageEnumRiskCheck(string value) : base(value)
    {
    }

    public static readonly MessageEnumRiskCheck Enable = new("enable");

    public static readonly MessageEnumRiskCheck Disable = new("disable");

    public TResult Match<TResult>(Func<TResult> onEnable, Func<TResult> onDisable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enable => onEnable(),
            _ when this == Disable => onDisable(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnable, Action onDisable, Action<string> otherwise)
    {
        if (this == Enable) onEnable();
        else if (this == Disable) onDisable();
        else otherwise(Value);
    }
}
