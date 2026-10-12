using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// A string specifying the conversion status of the verification. A conversion happens when the user is able to provide the correct code. Possible values are <c>CONVERTED</c> and <c>UNCONVERTED</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VerificationAttemptEnumConversionStatus>))]
public sealed record VerificationAttemptEnumConversionStatus : OpenStringEnum<VerificationAttemptEnumConversionStatus>
{
    private VerificationAttemptEnumConversionStatus(string value) : base(value)
    {
    }

    public static readonly VerificationAttemptEnumConversionStatus Converted = new("converted");

    public static readonly VerificationAttemptEnumConversionStatus Unconverted = new("unconverted");

    public TResult Match<TResult>(Func<TResult> onConverted,
        Func<TResult> onUnconverted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Converted => onConverted(),
            _ when this == Unconverted => onUnconverted(),
            _ => otherwise(Value)
        };

    public void Match(Action onConverted, Action onUnconverted, Action<string> otherwise)
    {
        if (this == Converted) onConverted();
        else if (this == Unconverted) onUnconverted();
        else otherwise(Value);
    }
}
