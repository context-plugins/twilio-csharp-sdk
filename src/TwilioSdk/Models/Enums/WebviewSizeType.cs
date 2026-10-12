using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<WebviewSizeType>))]
public sealed record WebviewSizeType : OpenStringEnum<WebviewSizeType>
{
    private WebviewSizeType(string value) : base(value)
    {
    }

    public static readonly WebviewSizeType Tall = new("TALL");

    public static readonly WebviewSizeType Full = new("FULL");

    public static readonly WebviewSizeType Half = new("HALF");

    public static readonly WebviewSizeType None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onTall,
        Func<TResult> onFull,
        Func<TResult> onHalf,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Tall => onTall(),
            _ when this == Full => onFull(),
            _ when this == Half => onHalf(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onTall, Action onFull, Action onHalf, Action onNone, Action<string> otherwise)
    {
        if (this == Tall) onTall();
        else if (this == Full) onFull();
        else if (this == Half) onHalf();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
