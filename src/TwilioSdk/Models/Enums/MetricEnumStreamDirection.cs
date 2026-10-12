using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MetricEnumStreamDirection>))]
public sealed record MetricEnumStreamDirection : OpenStringEnum<MetricEnumStreamDirection>
{
    private MetricEnumStreamDirection(string value) : base(value)
    {
    }

    public static readonly MetricEnumStreamDirection Unknown = new("unknown");

    public static readonly MetricEnumStreamDirection Inbound = new("inbound");

    public static readonly MetricEnumStreamDirection Outbound = new("outbound");

    public static readonly MetricEnumStreamDirection Both = new("both");

    public TResult Match<TResult>(Func<TResult> onUnknown,
        Func<TResult> onInbound,
        Func<TResult> onOutbound,
        Func<TResult> onBoth,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unknown => onUnknown(),
            _ when this == Inbound => onInbound(),
            _ when this == Outbound => onOutbound(),
            _ when this == Both => onBoth(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknown, Action onInbound, Action onOutbound, Action onBoth, Action<string> otherwise)
    {
        if (this == Unknown) onUnknown();
        else if (this == Inbound) onInbound();
        else if (this == Outbound) onOutbound();
        else if (this == Both) onBoth();
        else otherwise(Value);
    }
}
