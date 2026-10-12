using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The description of the rejection reason provided by the losing carrier. This field may be null if the number has not been rejected by the losing carrier.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RejectionReason>))]
public sealed record RejectionReason : OpenStringEnum<RejectionReason>
{
    private RejectionReason(string value) : base(value)
    {
    }

    public static readonly RejectionReason ContactSupportRequired = new("CONTACT_SUPPORT_REQUIRED");

    public static readonly RejectionReason PhoneNumberWithCarrierRestriction = new(
        "PHONE_NUMBER_WITH_CARRIER_RESTRICTION");

    public static readonly RejectionReason PhoneNumberInactiveOrDisconnected = new(
        "PHONE_NUMBER_INACTIVE_OR_DISCONNECTED");

    public static readonly RejectionReason InvalidEndUserName = new("INVALID_END_USER_NAME");

    public static readonly RejectionReason InvalidAddress = new("INVALID_ADDRESS");

    public static readonly RejectionReason InvalidPin = new("INVALID_PIN");

    public static readonly RejectionReason InvalidAccountNumber = new("INVALID_ACCOUNT_NUMBER");

    public TResult Match<TResult>(Func<TResult> onContactSupportRequired,
        Func<TResult> onPhoneNumberWithCarrierRestriction,
        Func<TResult> onPhoneNumberInactiveOrDisconnected,
        Func<TResult> onInvalidEndUserName,
        Func<TResult> onInvalidAddress,
        Func<TResult> onInvalidPin,
        Func<TResult> onInvalidAccountNumber,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ContactSupportRequired => onContactSupportRequired(),
            _ when this == PhoneNumberWithCarrierRestriction => onPhoneNumberWithCarrierRestriction(),
            _ when this == PhoneNumberInactiveOrDisconnected => onPhoneNumberInactiveOrDisconnected(),
            _ when this == InvalidEndUserName => onInvalidEndUserName(),
            _ when this == InvalidAddress => onInvalidAddress(),
            _ when this == InvalidPin => onInvalidPin(),
            _ when this == InvalidAccountNumber => onInvalidAccountNumber(),
            _ => otherwise(Value)
        };

    public void Match(Action onContactSupportRequired,
        Action onPhoneNumberWithCarrierRestriction,
        Action onPhoneNumberInactiveOrDisconnected,
        Action onInvalidEndUserName,
        Action onInvalidAddress,
        Action onInvalidPin,
        Action onInvalidAccountNumber,
        Action<string> otherwise)
    {
        if (this == ContactSupportRequired) onContactSupportRequired();
        else if (this == PhoneNumberWithCarrierRestriction) onPhoneNumberWithCarrierRestriction();
        else if (this == PhoneNumberInactiveOrDisconnected) onPhoneNumberInactiveOrDisconnected();
        else if (this == InvalidEndUserName) onInvalidEndUserName();
        else if (this == InvalidAddress) onInvalidAddress();
        else if (this == InvalidPin) onInvalidPin();
        else if (this == InvalidAccountNumber) onInvalidAccountNumber();
        else otherwise(Value);
    }
}
