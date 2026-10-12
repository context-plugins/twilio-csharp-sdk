using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The field in the <see href="https://www.twilio.com/docs/usage/api/usage-record">UsageRecord</see> resource that fires the trigger.  Can be: <c>count</c>, <c>usage</c>, or <c>price</c>, as described in the <see href="https://www.twilio.com/docs/usage/api/usage-record#usage-count-price">UsageRecords documentation</see>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UsageTriggerEnumTriggerField>))]
public sealed record UsageTriggerEnumTriggerField : OpenStringEnum<UsageTriggerEnumTriggerField>
{
    private UsageTriggerEnumTriggerField(string value) : base(value)
    {
    }

    public static readonly UsageTriggerEnumTriggerField Count = new("count");

    public static readonly UsageTriggerEnumTriggerField Usage = new("usage");

    public static readonly UsageTriggerEnumTriggerField Price = new("price");

    public TResult Match<TResult>(Func<TResult> onCount,
        Func<TResult> onUsage,
        Func<TResult> onPrice,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Count => onCount(),
            _ when this == Usage => onUsage(),
            _ when this == Price => onPrice(),
            _ => otherwise(Value)
        };

    public void Match(Action onCount, Action onUsage, Action onPrice, Action<string> otherwise)
    {
        if (this == Count) onCount();
        else if (this == Usage) onUsage();
        else if (this == Price) onPrice();
        else otherwise(Value);
    }
}
