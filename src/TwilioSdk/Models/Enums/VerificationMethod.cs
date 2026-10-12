using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The verification method.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VerificationMethod>))]
public sealed record VerificationMethod : OpenStringEnum<VerificationMethod>
{
    private VerificationMethod(string value) : base(value)
    {
    }

    public static readonly VerificationMethod Sms = new("sms");

    public static readonly VerificationMethod Voice = new("voice");

    public TResult Match<TResult>(Func<TResult> onSms, Func<TResult> onVoice, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sms => onSms(),
            _ when this == Voice => onVoice(),
            _ => otherwise(Value)
        };

    public void Match(Action onSms, Action onVoice, Action<string> otherwise)
    {
        if (this == Sms) onSms();
        else if (this == Voice) onVoice();
        else otherwise(Value);
    }
}
