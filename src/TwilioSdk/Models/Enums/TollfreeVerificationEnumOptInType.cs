using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Describe how a user opts-in to text messages.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TollfreeVerificationEnumOptInType>))]
public sealed record TollfreeVerificationEnumOptInType : OpenStringEnum<TollfreeVerificationEnumOptInType>
{
    private TollfreeVerificationEnumOptInType(string value) : base(value)
    {
    }

    public static readonly TollfreeVerificationEnumOptInType Verbal = new("VERBAL");

    public static readonly TollfreeVerificationEnumOptInType WebForm = new("WEB_FORM");

    public static readonly TollfreeVerificationEnumOptInType PaperForm = new("PAPER_FORM");

    public static readonly TollfreeVerificationEnumOptInType ViaText = new("VIA_TEXT");

    public static readonly TollfreeVerificationEnumOptInType MobileQrCode = new("MOBILE_QR_CODE");

    public static readonly TollfreeVerificationEnumOptInType Import = new("IMPORT");

    public static readonly TollfreeVerificationEnumOptInType ImportPleaseReplace = new("IMPORT_PLEASE_REPLACE");

    public TResult Match<TResult>(Func<TResult> onVerbal,
        Func<TResult> onWebForm,
        Func<TResult> onPaperForm,
        Func<TResult> onViaText,
        Func<TResult> onMobileQrCode,
        Func<TResult> onImport,
        Func<TResult> onImportPleaseReplace,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Verbal => onVerbal(),
            _ when this == WebForm => onWebForm(),
            _ when this == PaperForm => onPaperForm(),
            _ when this == ViaText => onViaText(),
            _ when this == MobileQrCode => onMobileQrCode(),
            _ when this == Import => onImport(),
            _ when this == ImportPleaseReplace => onImportPleaseReplace(),
            _ => otherwise(Value)
        };

    public void Match(Action onVerbal,
        Action onWebForm,
        Action onPaperForm,
        Action onViaText,
        Action onMobileQrCode,
        Action onImport,
        Action onImportPleaseReplace,
        Action<string> otherwise)
    {
        if (this == Verbal) onVerbal();
        else if (this == WebForm) onWebForm();
        else if (this == PaperForm) onPaperForm();
        else if (this == ViaText) onViaText();
        else if (this == MobileQrCode) onMobileQrCode();
        else if (this == Import) onImport();
        else if (this == ImportPleaseReplace) onImportPleaseReplace();
        else otherwise(Value);
    }
}
