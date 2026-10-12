using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SyncListItemEnumQueryFromBoundType>))]
public sealed record SyncListItemEnumQueryFromBoundType : OpenStringEnum<SyncListItemEnumQueryFromBoundType>
{
    private SyncListItemEnumQueryFromBoundType(string value) : base(value)
    {
    }

    public static readonly SyncListItemEnumQueryFromBoundType Inclusive = new("inclusive");

    public static readonly SyncListItemEnumQueryFromBoundType Exclusive = new("exclusive");

    public TResult Match<TResult>(Func<TResult> onInclusive,
        Func<TResult> onExclusive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inclusive => onInclusive(),
            _ when this == Exclusive => onExclusive(),
            _ => otherwise(Value)
        };

    public void Match(Action onInclusive, Action onExclusive, Action<string> otherwise)
    {
        if (this == Inclusive) onInclusive();
        else if (this == Exclusive) onExclusive();
        else otherwise(Value);
    }
}
