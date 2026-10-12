using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TrafficType>))]
public sealed record TrafficType : OpenStringEnum<TrafficType>
{
    private TrafficType(string value) : base(value)
    {
    }

    public static readonly TrafficType Transactional = new("TRANSACTIONAL");

    public static readonly TrafficType Promotional = new("PROMOTIONAL");

    public static readonly TrafficType Both = new("BOTH");

    public TResult Match<TResult>(Func<TResult> onTransactional,
        Func<TResult> onPromotional,
        Func<TResult> onBoth,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Transactional => onTransactional(),
            _ when this == Promotional => onPromotional(),
            _ when this == Both => onBoth(),
            _ => otherwise(Value)
        };

    public void Match(Action onTransactional, Action onPromotional, Action onBoth, Action<string> otherwise)
    {
        if (this == Transactional) onTransactional();
        else if (this == Promotional) onPromotional();
        else if (this == Both) onBoth();
        else otherwise(Value);
    }
}
