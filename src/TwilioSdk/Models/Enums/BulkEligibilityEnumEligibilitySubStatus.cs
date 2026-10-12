using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BulkEligibilityEnumEligibilitySubStatus>))]
public sealed record BulkEligibilityEnumEligibilitySubStatus : OpenStringEnum<BulkEligibilityEnumEligibilitySubStatus>
{
    private BulkEligibilityEnumEligibilitySubStatus(string value) : base(value)
    {
    }

    public static readonly BulkEligibilityEnumEligibilitySubStatus CountryIneligible = new("country-ineligible");

    public static readonly BulkEligibilityEnumEligibilitySubStatus NumberFormatIneligible = new(
        "number-format-ineligible");

    public static readonly BulkEligibilityEnumEligibilitySubStatus NumberTypeIneligible = new("number-type-ineligible");

    public static readonly BulkEligibilityEnumEligibilitySubStatus CarrierIneligible = new("carrier-ineligible");

    public static readonly BulkEligibilityEnumEligibilitySubStatus AlreadyInTwilio = new("already-in-twilio");

    public static readonly BulkEligibilityEnumEligibilitySubStatus InternalProcessingError = new(
        "internal-processing-error");

    public static readonly BulkEligibilityEnumEligibilitySubStatus InvalidPhoneNumber = new("invalid-phone-number");

    public static readonly BulkEligibilityEnumEligibilitySubStatus InvalidHostingAccountSid = new(
        "invalid-hosting-account-sid");

    public static readonly BulkEligibilityEnumEligibilitySubStatus Eligible = new("eligible");

    public static readonly BulkEligibilityEnumEligibilitySubStatus EligibleByManualProcess = new(
        "eligible-by-manual-process");

    public TResult Match<TResult>(Func<TResult> onCountryIneligible,
        Func<TResult> onNumberFormatIneligible,
        Func<TResult> onNumberTypeIneligible,
        Func<TResult> onCarrierIneligible,
        Func<TResult> onAlreadyInTwilio,
        Func<TResult> onInternalProcessingError,
        Func<TResult> onInvalidPhoneNumber,
        Func<TResult> onInvalidHostingAccountSid,
        Func<TResult> onEligible,
        Func<TResult> onEligibleByManualProcess,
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
            _ when this == EligibleByManualProcess => onEligibleByManualProcess(),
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
        Action onEligibleByManualProcess,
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
        else if (this == EligibleByManualProcess) onEligibleByManualProcess();
        else otherwise(Value);
    }
}
