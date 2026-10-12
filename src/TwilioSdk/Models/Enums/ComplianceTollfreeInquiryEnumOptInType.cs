using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Describe how a user opts-in to text messages.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComplianceTollfreeInquiryEnumOptInType>))]
public sealed record ComplianceTollfreeInquiryEnumOptInType : OpenStringEnum<ComplianceTollfreeInquiryEnumOptInType>
{
    private ComplianceTollfreeInquiryEnumOptInType(string value) : base(value)
    {
    }

    public static readonly ComplianceTollfreeInquiryEnumOptInType Verbal = new("VERBAL");

    public static readonly ComplianceTollfreeInquiryEnumOptInType WebForm = new("WEB_FORM");

    public static readonly ComplianceTollfreeInquiryEnumOptInType PaperForm = new("PAPER_FORM");

    public static readonly ComplianceTollfreeInquiryEnumOptInType ViaText = new("VIA_TEXT");

    public static readonly ComplianceTollfreeInquiryEnumOptInType MobileQrCode = new("MOBILE_QR_CODE");

    public TResult Match<TResult>(Func<TResult> onVerbal,
        Func<TResult> onWebForm,
        Func<TResult> onPaperForm,
        Func<TResult> onViaText,
        Func<TResult> onMobileQrCode,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Verbal => onVerbal(),
            _ when this == WebForm => onWebForm(),
            _ when this == PaperForm => onPaperForm(),
            _ when this == ViaText => onViaText(),
            _ when this == MobileQrCode => onMobileQrCode(),
            _ => otherwise(Value)
        };

    public void Match(Action onVerbal,
        Action onWebForm,
        Action onPaperForm,
        Action onViaText,
        Action onMobileQrCode,
        Action<string> otherwise)
    {
        if (this == Verbal) onVerbal();
        else if (this == WebForm) onWebForm();
        else if (this == PaperForm) onPaperForm();
        else if (this == ViaText) onViaText();
        else if (this == MobileQrCode) onMobileQrCode();
        else otherwise(Value);
    }
}
