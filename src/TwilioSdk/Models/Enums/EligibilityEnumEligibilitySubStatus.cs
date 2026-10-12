using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EligibilityEnumEligibilitySubStatus>))]
public sealed record EligibilityEnumEligibilitySubStatus : OpenStringEnum<EligibilityEnumEligibilitySubStatus>
{
    private EligibilityEnumEligibilitySubStatus(string value) : base(value)
    {
    }

    public static readonly EligibilityEnumEligibilitySubStatus CountryIneligible = new("country-ineligible");

    public static readonly EligibilityEnumEligibilitySubStatus NumberFormatIneligible = new("number-format-ineligible");

    public static readonly EligibilityEnumEligibilitySubStatus NumberTypeIneligible = new("number-type-ineligible");

    public static readonly EligibilityEnumEligibilitySubStatus CarrierIneligible = new("carrier-ineligible");

    public static readonly EligibilityEnumEligibilitySubStatus AlreadyInTwilio = new("already-in-twilio");

    public static readonly EligibilityEnumEligibilitySubStatus InternalProcessingError = new(
        "internal-processing-error");

    public static readonly EligibilityEnumEligibilitySubStatus InvalidPhoneNumber = new("invalid-phone-number");

    public static readonly EligibilityEnumEligibilitySubStatus InvalidHostingAccountSid = new(
        "invalid-hosting-account-sid");

    public static readonly EligibilityEnumEligibilitySubStatus Eligible = new("eligible");

    public TResult Match<TResult>(Func<TResult> onCountryIneligible,
        Func<TResult> onNumberFormatIneligible,
        Func<TResult> onNumberTypeIneligible,
        Func<TResult> onCarrierIneligible,
        Func<TResult> onAlreadyInTwilio,
        Func<TResult> onInternalProcessingError,
        Func<TResult> onInvalidPhoneNumber,
        Func<TResult> onInvalidHostingAccountSid,
        Func<TResult> onEligible,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CountryIneligible => onCountryIneligible(),
            _ when this == NumberFormatIneligible => onNumberFormatIneligible(),
            _ when this == NumberTypeIneligible => onNumberTypeIneligible(),
            _ when this == CarrierIneligible => onCarrierIneligible(),
            _ when this == AlreadyInTwilio => onAlreadyInTwilio(),
            _ when this == InternalProcessingError => onInternalProcessingError(),
            _ when this == InvalidPhoneNumber => onInvalidPhoneNumber(),
            _ when this == InvalidHostingAccountSid => onInvalidHostingAccountSid(),
            _ when this == Eligible => onEligible(),
            _ => otherwise(Value)
        };

    public void Match(Action onCountryIneligible,
        Action onNumberFormatIneligible,
        Action onNumberTypeIneligible,
        Action onCarrierIneligible,
        Action onAlreadyInTwilio,
        Action onInternalProcessingError,
        Action onInvalidPhoneNumber,
        Action onInvalidHostingAccountSid,
        Action onEligible,
        Action<string> otherwise)
    {
        if (this == CountryIneligible) onCountryIneligible();
        else if (this == NumberFormatIneligible) onNumberFormatIneligible();
        else if (this == NumberTypeIneligible) onNumberTypeIneligible();
        else if (this == CarrierIneligible) onCarrierIneligible();
        else if (this == AlreadyInTwilio) onAlreadyInTwilio();
        else if (this == InternalProcessingError) onInternalProcessingError();
        else if (this == InvalidPhoneNumber) onInvalidPhoneNumber();
        else if (this == InvalidHostingAccountSid) onInvalidHostingAccountSid();
        else if (this == Eligible) onEligible();
        else otherwise(Value);
    }
}
