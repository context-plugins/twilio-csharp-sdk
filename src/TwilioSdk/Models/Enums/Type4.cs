using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Type of interruption event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type4>))]
public sealed record Type4 : OpenStringEnum<Type4>
{
    private Type4(string value) : base(value)
    {
    }

    public static readonly Type4 Dtmf = new("DTMF");

    public static readonly Type4 Speech = new("SPEECH");

    public TResult Match<TResult>(Func<TResult> onDtmf, Func<TResult> onSpeech, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Dtmf => onDtmf(),
            _ when this == Speech => onSpeech(),
            _ => otherwise(Value)
        };

    public void Match(Action onDtmf, Action onSpeech, Action<string> otherwise)
    {
        if (this == Dtmf) onDtmf();
        else if (this == Speech) onSpeech();
        else otherwise(Value);
    }
}
