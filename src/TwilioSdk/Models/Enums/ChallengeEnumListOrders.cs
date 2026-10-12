using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ChallengeEnumListOrders>))]
public sealed record ChallengeEnumListOrders : OpenStringEnum<ChallengeEnumListOrders>
{
    private ChallengeEnumListOrders(string value) : base(value)
    {
    }

    public static readonly ChallengeEnumListOrders Asc = new("asc");

    public static readonly ChallengeEnumListOrders Desc = new("desc");

    public TResult Match<TResult>(Func<TResult> onAsc, Func<TResult> onDesc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Asc => onAsc(),
            _ when this == Desc => onDesc(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsc, Action onDesc, Action<string> otherwise)
    {
        if (this == Asc) onAsc();
        else if (this == Desc) onDesc();
        else otherwise(Value);
    }
}
