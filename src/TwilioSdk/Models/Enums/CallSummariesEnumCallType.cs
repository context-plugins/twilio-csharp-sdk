using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CallSummariesEnumCallType>))]
public sealed record CallSummariesEnumCallType : OpenStringEnum<CallSummariesEnumCallType>
{
    private CallSummariesEnumCallType(string value) : base(value)
    {
    }

    public static readonly CallSummariesEnumCallType Carrier = new("carrier");

    public static readonly CallSummariesEnumCallType Sip = new("sip");

    public static readonly CallSummariesEnumCallType Trunking = new("trunking");

    public static readonly CallSummariesEnumCallType Client = new("client");

    public static readonly CallSummariesEnumCallType Whatsapp = new("whatsapp");

    public TResult Match<TResult>(Func<TResult> onCarrier,
        Func<TResult> onSip,
        Func<TResult> onTrunking,
        Func<TResult> onClient,
        Func<TResult> onWhatsapp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Carrier => onCarrier(),
            _ when this == Sip => onSip(),
            _ when this == Trunking => onTrunking(),
            _ when this == Client => onClient(),
            _ when this == Whatsapp => onWhatsapp(),
            _ => otherwise(Value)
        };

    public void Match(Action onCarrier,
        Action onSip,
        Action onTrunking,
        Action onClient,
        Action onWhatsapp,
        Action<string> otherwise)
    {
        if (this == Carrier) onCarrier();
        else if (this == Sip) onSip();
        else if (this == Trunking) onTrunking();
        else if (this == Client) onClient();
        else if (this == Whatsapp) onWhatsapp();
        else otherwise(Value);
    }
}
