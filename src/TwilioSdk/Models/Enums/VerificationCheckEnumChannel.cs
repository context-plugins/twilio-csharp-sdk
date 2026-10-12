using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The verification method to use. One of: <see href="https://www.twilio.com/docs/verify/email"><c>email</c></see>, <c>sms</c>, <c>whatsapp</c>, <c>call</c>, or <c>sna</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VerificationCheckEnumChannel>))]
public sealed record VerificationCheckEnumChannel : OpenStringEnum<VerificationCheckEnumChannel>
{
    private VerificationCheckEnumChannel(string value) : base(value)
    {
    }

    public static readonly VerificationCheckEnumChannel Sms = new("sms");

    public static readonly VerificationCheckEnumChannel Call = new("call");

    public static readonly VerificationCheckEnumChannel Email = new("email");

    public static readonly VerificationCheckEnumChannel Whatsapp = new("whatsapp");

    public static readonly VerificationCheckEnumChannel Sna = new("sna");

    public TResult Match<TResult>(Func<TResult> onSms,
        Func<TResult> onCall,
        Func<TResult> onEmail,
        Func<TResult> onWhatsapp,
        Func<TResult> onSna,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sms => onSms(),
            _ when this == Call => onCall(),
            _ when this == Email => onEmail(),
            _ when this == Whatsapp => onWhatsapp(),
            _ when this == Sna => onSna(),
            _ => otherwise(Value)
        };

    public void Match(Action onSms,
        Action onCall,
        Action onEmail,
        Action onWhatsapp,
        Action onSna,
        Action<string> otherwise)
    {
        if (this == Sms) onSms();
        else if (this == Call) onCall();
        else if (this == Email) onEmail();
        else if (this == Whatsapp) onWhatsapp();
        else if (this == Sna) onSna();
        else otherwise(Value);
    }
}
