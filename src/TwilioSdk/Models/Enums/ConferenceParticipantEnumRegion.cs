using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ConferenceParticipantEnumRegion>))]
public sealed record ConferenceParticipantEnumRegion : OpenStringEnum<ConferenceParticipantEnumRegion>
{
    private ConferenceParticipantEnumRegion(string value) : base(value)
    {
    }

    public static readonly ConferenceParticipantEnumRegion Us1 = new("us1");

    public static readonly ConferenceParticipantEnumRegion Us2 = new("us2");

    public static readonly ConferenceParticipantEnumRegion Au1 = new("au1");

    public static readonly ConferenceParticipantEnumRegion Br1 = new("br1");

    public static readonly ConferenceParticipantEnumRegion Ie1 = new("ie1");

    public static readonly ConferenceParticipantEnumRegion Jp1 = new("jp1");

    public static readonly ConferenceParticipantEnumRegion Sg1 = new("sg1");

    public static readonly ConferenceParticipantEnumRegion De1 = new("de1");

    public static readonly ConferenceParticipantEnumRegion In1 = new("in1");

    public TResult Match<TResult>(Func<TResult> onUs1,
        Func<TResult> onUs2,
        Func<TResult> onAu1,
        Func<TResult> onBr1,
        Func<TResult> onIe1,
        Func<TResult> onJp1,
        Func<TResult> onSg1,
        Func<TResult> onDe1,
        Func<TResult> onIn1,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Us1 => onUs1(),
            _ when this == Us2 => onUs2(),
            _ when this == Au1 => onAu1(),
            _ when this == Br1 => onBr1(),
            _ when this == Ie1 => onIe1(),
            _ when this == Jp1 => onJp1(),
            _ when this == Sg1 => onSg1(),
            _ when this == De1 => onDe1(),
            _ when this == In1 => onIn1(),
            _ => otherwise(Value)
        };

    public void Match(Action onUs1,
        Action onUs2,
        Action onAu1,
        Action onBr1,
        Action onIe1,
        Action onJp1,
        Action onSg1,
        Action onDe1,
        Action onIn1,
        Action<string> otherwise)
    {
        if (this == Us1) onUs1();
        else if (this == Us2) onUs2();
        else if (this == Au1) onAu1();
        else if (this == Br1) onBr1();
        else if (this == Ie1) onIe1();
        else if (this == Jp1) onJp1();
        else if (this == Sg1) onSg1();
        else if (this == De1) onDe1();
        else if (this == In1) onIn1();
        else otherwise(Value);
    }
}
