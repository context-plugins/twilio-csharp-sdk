using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Whether the phone number is enabled for emergency calling.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DependentPhoneNumberEnumEmergencyStatus>))]
public sealed record DependentPhoneNumberEnumEmergencyStatus : OpenStringEnum<DependentPhoneNumberEnumEmergencyStatus>
{
    private DependentPhoneNumberEnumEmergencyStatus(string value) : base(value)
    {
    }

    public static readonly DependentPhoneNumberEnumEmergencyStatus Active = new("Active");

    public static readonly DependentPhoneNumberEnumEmergencyStatus Inactive = new("Inactive");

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
