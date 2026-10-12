using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The parameter displays if emergency calling is enabled for this number. Active numbers may place emergency calls by dialing valid emergency numbers for the country.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IncomingPhoneNumberEnumEmergencyStatus>))]
public sealed record IncomingPhoneNumberEnumEmergencyStatus : OpenStringEnum<IncomingPhoneNumberEnumEmergencyStatus>
{
    private IncomingPhoneNumberEnumEmergencyStatus(string value) : base(value)
    {
    }

    public static readonly IncomingPhoneNumberEnumEmergencyStatus Active = new("Active");

    public static readonly IncomingPhoneNumberEnumEmergencyStatus Inactive = new("Inactive");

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
