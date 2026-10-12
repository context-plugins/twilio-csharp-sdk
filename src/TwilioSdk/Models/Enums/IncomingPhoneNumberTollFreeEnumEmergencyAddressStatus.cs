using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of address registration with emergency services. A registered emergency address will be used during handling of emergency calls from this number.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IncomingPhoneNumberTollFreeEnumEmergencyAddressStatus>))]
public sealed record IncomingPhoneNumberTollFreeEnumEmergencyAddressStatus : OpenStringEnum<IncomingPhoneNumberTollFreeEnumEmergencyAddressStatus>
{
    private IncomingPhoneNumberTollFreeEnumEmergencyAddressStatus(string value) : base(value)
    {
    }

    public static readonly IncomingPhoneNumberTollFreeEnumEmergencyAddressStatus Registered = new("registered");

    public static readonly IncomingPhoneNumberTollFreeEnumEmergencyAddressStatus Unregistered = new("unregistered");

    public static readonly IncomingPhoneNumberTollFreeEnumEmergencyAddressStatus PendingRegistration = new(
        "pending-registration");

    public static readonly IncomingPhoneNumberTollFreeEnumEmergencyAddressStatus RegistrationFailure = new(
        "registration-failure");

    public static readonly IncomingPhoneNumberTollFreeEnumEmergencyAddressStatus PendingUnregistration = new(
        "pending-unregistration");

    public static readonly IncomingPhoneNumberTollFreeEnumEmergencyAddressStatus UnregistrationFailure = new(
        "unregistration-failure");

    public TResult Match<TResult>(Func<TResult> onRegistered,
        Func<TResult> onUnregistered,
        Func<TResult> onPendingRegistration,
        Func<TResult> onRegistrationFailure,
        Func<TResult> onPendingUnregistration,
        Func<TResult> onUnregistrationFailure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Registered => onRegistered(),
            _ when this == Unregistered => onUnregistered(),
            _ when this == PendingRegistration => onPendingRegistration(),
            _ when this == RegistrationFailure => onRegistrationFailure(),
            _ when this == PendingUnregistration => onPendingUnregistration(),
            _ when this == UnregistrationFailure => onUnregistrationFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onRegistered,
        Action onUnregistered,
        Action onPendingRegistration,
        Action onRegistrationFailure,
        Action onPendingUnregistration,
        Action onUnregistrationFailure,
        Action<string> otherwise)
    {
        if (this == Registered) onRegistered();
        else if (this == Unregistered) onUnregistered();
        else if (this == PendingRegistration) onPendingRegistration();
        else if (this == RegistrationFailure) onRegistrationFailure();
        else if (this == PendingUnregistration) onPendingUnregistration();
        else if (this == UnregistrationFailure) onUnregistrationFailure();
        else otherwise(Value);
    }
}
