using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The frequency of a recurring UsageTrigger.  Can be: <c>daily</c>, <c>monthly</c>, or <c>yearly</c> for recurring triggers or empty for non-recurring triggers. A trigger will only fire once during each period. Recurring times are in GMT.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UsageTriggerEnumRecurring>))]
public sealed record UsageTriggerEnumRecurring : OpenStringEnum<UsageTriggerEnumRecurring>
{
    private UsageTriggerEnumRecurring(string value) : base(value)
    {
    }

    public static readonly UsageTriggerEnumRecurring Daily = new("daily");

    public static readonly UsageTriggerEnumRecurring Monthly = new("monthly");

    public static readonly UsageTriggerEnumRecurring Yearly = new("yearly");

    public static readonly UsageTriggerEnumRecurring Alltime = new("alltime");

    public TResult Match<TResult>(Func<TResult> onDaily,
        Func<TResult> onMonthly,
        Func<TResult> onYearly,
        Func<TResult> onAlltime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Daily => onDaily(),
            _ when this == Monthly => onMonthly(),
            _ when this == Yearly => onYearly(),
            _ when this == Alltime => onAlltime(),
            _ => otherwise(Value)
        };

    public void Match(Action onDaily, Action onMonthly, Action onYearly, Action onAlltime, Action<string> otherwise)
    {
        if (this == Daily) onDaily();
        else if (this == Monthly) onMonthly();
        else if (this == Yearly) onYearly();
        else if (this == Alltime) onAlltime();
        else otherwise(Value);
    }
}
