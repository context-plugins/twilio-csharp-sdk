using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Reserved.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceEnumScanMessageContent>))]
public sealed record ServiceEnumScanMessageContent : OpenStringEnum<ServiceEnumScanMessageContent>
{
    private ServiceEnumScanMessageContent(string value) : base(value)
    {
    }

    public static readonly ServiceEnumScanMessageContent Inherit = new("inherit");

    public static readonly ServiceEnumScanMessageContent Enable = new("enable");

    public static readonly ServiceEnumScanMessageContent Disable = new("disable");

    public TResult Match<TResult>(Func<TResult> onInherit,
        Func<TResult> onEnable,
        Func<TResult> onDisable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inherit => onInherit(),
            _ when this == Enable => onEnable(),
            _ when this == Disable => onDisable(),
            _ => otherwise(Value)
        };

    public void Match(Action onInherit, Action onEnable, Action onDisable, Action<string> otherwise)
    {
        if (this == Inherit) onInherit();
        else if (this == Enable) onEnable();
        else if (this == Disable) onDisable();
        else otherwise(Value);
    }
}
