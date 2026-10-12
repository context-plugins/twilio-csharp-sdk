using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ConferenceParticipantEnumCallDirection>))]
public sealed record ConferenceParticipantEnumCallDirection : OpenStringEnum<ConferenceParticipantEnumCallDirection>
{
    private ConferenceParticipantEnumCallDirection(string value) : base(value)
    {
    }

    public static readonly ConferenceParticipantEnumCallDirection Inbound = new("inbound");

    public static readonly ConferenceParticipantEnumCallDirection Outbound = new("outbound");

    public TResult Match<TResult>(Func<TResult> onInbound, Func<TResult> onOutbound, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inbound => onInbound(),
            _ when this == Outbound => onOutbound(),
            _ => otherwise(Value)
        };

    public void Match(Action onInbound, Action onOutbound, Action<string> otherwise)
    {
        if (this == Inbound) onInbound();
        else if (this == Outbound) onOutbound();
        else otherwise(Value);
    }
}
