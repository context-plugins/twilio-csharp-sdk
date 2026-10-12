using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Business customer type
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BusinessIdentity>))]
public sealed record BusinessIdentity : OpenStringEnum<BusinessIdentity>
{
    private BusinessIdentity(string value) : base(value)
    {
    }

    public static readonly BusinessIdentity Direct = new("DIRECT");

    public static readonly BusinessIdentity Isv = new("ISV");

    public TResult Match<TResult>(Func<TResult> onDirect, Func<TResult> onIsv, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Direct => onDirect(),
            _ when this == Isv => onIsv(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirect, Action onIsv, Action<string> otherwise)
    {
        if (this == Direct) onDirect();
        else if (this == Isv) onIsv();
        else otherwise(Value);
    }
}
