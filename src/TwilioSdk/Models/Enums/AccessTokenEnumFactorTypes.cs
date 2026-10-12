using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The Type of the Factor. Currently only <c>push</c> is supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccessTokenEnumFactorTypes>))]
public sealed record AccessTokenEnumFactorTypes : OpenStringEnum<AccessTokenEnumFactorTypes>
{
    private AccessTokenEnumFactorTypes(string value) : base(value)
    {
    }

    public static readonly AccessTokenEnumFactorTypes Push = new("push");

    public TResult Match<TResult>(Func<TResult> onPush, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Push => onPush(),
            _ => otherwise(Value)
        };

    public void Match(Action onPush, Action<string> otherwise)
    {
        if (this == Push) onPush();
        else otherwise(Value);
    }
}
