using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<LeaseType>))]
public sealed record LeaseType : OpenStringEnum<LeaseType>
{
    private LeaseType(string value) : base(value)
    {
    }

    public static readonly LeaseType Random = new("RANDOM");

    public static readonly LeaseType Vanity = new("VANITY");

    public static readonly LeaseType SelfLeased = new("SELF_LEASED");

    public TResult Match<TResult>(Func<TResult> onRandom,
        Func<TResult> onVanity,
        Func<TResult> onSelfLeased,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Random => onRandom(),
            _ when this == Vanity => onVanity(),
            _ when this == SelfLeased => onSelfLeased(),
            _ => otherwise(Value)
        };

    public void Match(Action onRandom, Action onVanity, Action onSelfLeased, Action<string> otherwise)
    {
        if (this == Random) onRandom();
        else if (this == Vanity) onVanity();
        else if (this == SelfLeased) onSelfLeased();
        else otherwise(Value);
    }
}
