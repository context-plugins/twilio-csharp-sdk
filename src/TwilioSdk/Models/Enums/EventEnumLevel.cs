using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EventEnumLevel>))]
public sealed record EventEnumLevel : OpenStringEnum<EventEnumLevel>
{
    private EventEnumLevel(string value) : base(value)
    {
    }

    public static readonly EventEnumLevel Unknown = new("UNKNOWN");

    public static readonly EventEnumLevel Debug = new("DEBUG");

    public static readonly EventEnumLevel Info = new("INFO");

    public static readonly EventEnumLevel Warning = new("WARNING");

    public static readonly EventEnumLevel Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onUnknown,
        Func<TResult> onDebug,
        Func<TResult> onInfo,
        Func<TResult> onWarning,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unknown => onUnknown(),
            _ when this == Debug => onDebug(),
            _ when this == Info => onInfo(),
            _ when this == Warning => onWarning(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknown,
        Action onDebug,
        Action onInfo,
        Action onWarning,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Unknown) onUnknown();
        else if (this == Debug) onDebug();
        else if (this == Info) onInfo();
        else if (this == Warning) onWarning();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
