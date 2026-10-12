using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Contains reasons why a phone number is invalid. Possible values: TOO_SHORT, TOO_LONG, INVALID_BUT_POSSIBLE, INVALID_COUNTRY_CODE, INVALID_LENGTH, NOT_A_NUMBER.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValidationError>))]
public sealed record ValidationError : OpenStringEnum<ValidationError>
{
    private ValidationError(string value) : base(value)
    {
    }

    public static readonly ValidationError TooShort = new("TOO_SHORT");

    public static readonly ValidationError TooLong = new("TOO_LONG");

    public static readonly ValidationError InvalidButPossible = new("INVALID_BUT_POSSIBLE");

    public static readonly ValidationError InvalidCountryCode = new("INVALID_COUNTRY_CODE");

    public static readonly ValidationError InvalidLength = new("INVALID_LENGTH");

    public static readonly ValidationError NotANumber = new("NOT_A_NUMBER");

    public TResult Match<TResult>(Func<TResult> onTooShort,
        Func<TResult> onTooLong,
        Func<TResult> onInvalidButPossible,
        Func<TResult> onInvalidCountryCode,
        Func<TResult> onInvalidLength,
        Func<TResult> onNotANumber,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TooShort => onTooShort(),
            _ when this == TooLong => onTooLong(),
            _ when this == InvalidButPossible => onInvalidButPossible(),
            _ when this == InvalidCountryCode => onInvalidCountryCode(),
            _ when this == InvalidLength => onInvalidLength(),
            _ when this == NotANumber => onNotANumber(),
            _ => otherwise(Value)
        };

    public void Match(Action onTooShort,
        Action onTooLong,
        Action onInvalidButPossible,
        Action onInvalidCountryCode,
        Action onInvalidLength,
        Action onNotANumber,
        Action<string> otherwise)
    {
        if (this == TooShort) onTooShort();
        else if (this == TooLong) onTooLong();
        else if (this == InvalidButPossible) onInvalidButPossible();
        else if (this == InvalidCountryCode) onInvalidCountryCode();
        else if (this == InvalidLength) onInvalidLength();
        else if (this == NotANumber) onNotANumber();
        else otherwise(Value);
    }
}
