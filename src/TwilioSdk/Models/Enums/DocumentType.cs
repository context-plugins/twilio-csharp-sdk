using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The type of document.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DocumentType>))]
public sealed record DocumentType : OpenStringEnum<DocumentType>
{
    private DocumentType(string value) : base(value)
    {
    }

    public static readonly DocumentType ScLetterOfAuthorization = new("SC_LETTER_OF_AUTHORIZATION");

    public static readonly DocumentType CallToActionOrOptInMockup = new("CALL_TO_ACTION_OR_OPT_IN_MOCKUP");

    public static readonly DocumentType SmsCampaignTermsOfService = new("SMS_CAMPAIGN_TERMS_OF_SERVICE");

    public static readonly DocumentType SmsPrivacyPolicy = new("SMS_PRIVACY_POLICY");

    public static readonly DocumentType MigrationRequestLetter = new("MIGRATION_REQUEST_LETTER");

    public static readonly DocumentType ShortCodeLeaseReceipt = new("SHORT_CODE_LEASE_RECEIPT");

    public static readonly DocumentType AdditionalSupportingDocuments1 = new("ADDITIONAL_SUPPORTING_DOCUMENTS_1");

    public static readonly DocumentType AdditionalSupportingDocuments2 = new("ADDITIONAL_SUPPORTING_DOCUMENTS_2");

    public static readonly DocumentType AdditionalSupportingDocuments3 = new("ADDITIONAL_SUPPORTING_DOCUMENTS_3");

    public static readonly DocumentType AdditionalSupportingDocuments4 = new("ADDITIONAL_SUPPORTING_DOCUMENTS_4");

    public static readonly DocumentType AdditionalSupportingDocuments5 = new("ADDITIONAL_SUPPORTING_DOCUMENTS_5");

    public static readonly DocumentType AdditionalSupportingDocuments6 = new("ADDITIONAL_SUPPORTING_DOCUMENTS_6");

    public static readonly DocumentType AdditionalSupportingDocuments7 = new("ADDITIONAL_SUPPORTING_DOCUMENTS_7");

    public static readonly DocumentType AdditionalSupportingDocuments8 = new("ADDITIONAL_SUPPORTING_DOCUMENTS_8");

    public static readonly DocumentType AdditionalSupportingDocuments9 = new("ADDITIONAL_SUPPORTING_DOCUMENTS_9");

    public static readonly DocumentType AdditionalSupportingDocuments10 = new("ADDITIONAL_SUPPORTING_DOCUMENTS_10");

    public TResult Match<TResult>(Func<TResult> onScLetterOfAuthorization,
        Func<TResult> onCallToActionOrOptInMockup,
        Func<TResult> onSmsCampaignTermsOfService,
        Func<TResult> onSmsPrivacyPolicy,
        Func<TResult> onMigrationRequestLetter,
        Func<TResult> onShortCodeLeaseReceipt,
        Func<TResult> onAdditionalSupportingDocuments1,
        Func<TResult> onAdditionalSupportingDocuments2,
        Func<TResult> onAdditionalSupportingDocuments3,
        Func<TResult> onAdditionalSupportingDocuments4,
        Func<TResult> onAdditionalSupportingDocuments5,
        Func<TResult> onAdditionalSupportingDocuments6,
        Func<TResult> onAdditionalSupportingDocuments7,
        Func<TResult> onAdditionalSupportingDocuments8,
        Func<TResult> onAdditionalSupportingDocuments9,
        Func<TResult> onAdditionalSupportingDocuments10,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ScLetterOfAuthorization => onScLetterOfAuthorization(),
            _ when this == CallToActionOrOptInMockup => onCallToActionOrOptInMockup(),
            _ when this == SmsCampaignTermsOfService => onSmsCampaignTermsOfService(),
            _ when this == SmsPrivacyPolicy => onSmsPrivacyPolicy(),
            _ when this == MigrationRequestLetter => onMigrationRequestLetter(),
            _ when this == ShortCodeLeaseReceipt => onShortCodeLeaseReceipt(),
            _ when this == AdditionalSupportingDocuments1 => onAdditionalSupportingDocuments1(),
            _ when this == AdditionalSupportingDocuments2 => onAdditionalSupportingDocuments2(),
            _ when this == AdditionalSupportingDocuments3 => onAdditionalSupportingDocuments3(),
            _ when this == AdditionalSupportingDocuments4 => onAdditionalSupportingDocuments4(),
            _ when this == AdditionalSupportingDocuments5 => onAdditionalSupportingDocuments5(),
            _ when this == AdditionalSupportingDocuments6 => onAdditionalSupportingDocuments6(),
            _ when this == AdditionalSupportingDocuments7 => onAdditionalSupportingDocuments7(),
            _ when this == AdditionalSupportingDocuments8 => onAdditionalSupportingDocuments8(),
            _ when this == AdditionalSupportingDocuments9 => onAdditionalSupportingDocuments9(),
            _ when this == AdditionalSupportingDocuments10 => onAdditionalSupportingDocuments10(),
            _ => otherwise(Value)
        };

    public void Match(Action onScLetterOfAuthorization,
        Action onCallToActionOrOptInMockup,
        Action onSmsCampaignTermsOfService,
        Action onSmsPrivacyPolicy,
        Action onMigrationRequestLetter,
        Action onShortCodeLeaseReceipt,
        Action onAdditionalSupportingDocuments1,
        Action onAdditionalSupportingDocuments2,
        Action onAdditionalSupportingDocuments3,
        Action onAdditionalSupportingDocuments4,
        Action onAdditionalSupportingDocuments5,
        Action onAdditionalSupportingDocuments6,
        Action onAdditionalSupportingDocuments7,
        Action onAdditionalSupportingDocuments8,
        Action onAdditionalSupportingDocuments9,
        Action onAdditionalSupportingDocuments10,
        Action<string> otherwise)
    {
        if (this == ScLetterOfAuthorization) onScLetterOfAuthorization();
        else if (this == CallToActionOrOptInMockup) onCallToActionOrOptInMockup();
        else if (this == SmsCampaignTermsOfService) onSmsCampaignTermsOfService();
        else if (this == SmsPrivacyPolicy) onSmsPrivacyPolicy();
        else if (this == MigrationRequestLetter) onMigrationRequestLetter();
        else if (this == ShortCodeLeaseReceipt) onShortCodeLeaseReceipt();
        else if (this == AdditionalSupportingDocuments1) onAdditionalSupportingDocuments1();
        else if (this == AdditionalSupportingDocuments2) onAdditionalSupportingDocuments2();
        else if (this == AdditionalSupportingDocuments3) onAdditionalSupportingDocuments3();
        else if (this == AdditionalSupportingDocuments4) onAdditionalSupportingDocuments4();
        else if (this == AdditionalSupportingDocuments5) onAdditionalSupportingDocuments5();
        else if (this == AdditionalSupportingDocuments6) onAdditionalSupportingDocuments6();
        else if (this == AdditionalSupportingDocuments7) onAdditionalSupportingDocuments7();
        else if (this == AdditionalSupportingDocuments8) onAdditionalSupportingDocuments8();
        else if (this == AdditionalSupportingDocuments9) onAdditionalSupportingDocuments9();
        else if (this == AdditionalSupportingDocuments10) onAdditionalSupportingDocuments10();
        else otherwise(Value);
    }
}
