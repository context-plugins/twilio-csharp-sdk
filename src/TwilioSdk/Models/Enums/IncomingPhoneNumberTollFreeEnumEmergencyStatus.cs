using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The parameter displays if emergency calling is enabled for this number. Active numbers may place emergency calls by dialing valid emergency numbers for the country.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IncomingPhoneNumberTollFreeEnumEmergencyStatus>))]
public sealed record IncomingPhoneNumberTollFreeEnumEmergencyStatus : OpenStringEnum<IncomingPhoneNumberTollFreeEnumEmergencyStatus>
{
    private IncomingPhoneNumberTollFreeEnumEmergencyStatus(string value) : base(value)
    {
    }

    public static readonly IncomingPhoneNumberTollFreeEnumEmergencyStatus Active = new("Active");

    public static readonly IncomingPhoneNumberTollFreeEnumEmergencyStatus Inactive = new("Inactive");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
