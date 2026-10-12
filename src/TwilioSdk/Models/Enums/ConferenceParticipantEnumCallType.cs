using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ConferenceParticipantEnumCallType>))]
public sealed record ConferenceParticipantEnumCallType : OpenStringEnum<ConferenceParticipantEnumCallType>
{
    private ConferenceParticipantEnumCallType(string value) : base(value)
    {
    }

    public static readonly ConferenceParticipantEnumCallType Carrier = new("carrier");

    public static readonly ConferenceParticipantEnumCallType Client = new("client");

    public static readonly ConferenceParticipantEnumCallType Sip = new("sip");

    public TResult Match<TResult>(Func<TResult> onCarrier,
        Func<TResult> onClient,
        Func<TResult> onSip,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Carrier => onCarrier(),
            _ when this == Client => onClient(),
            _ when this == Sip => onSip(),
            _ => otherwise(Value)
        };

    public void Match(Action onCarrier, Action onClient, Action onSip, Action<string> otherwise)
    {
        if (this == Carrier) onCarrier();
        else if (this == Client) onClient();
        else if (this == Sip) onSip();
        else otherwise(Value);
    }
}
