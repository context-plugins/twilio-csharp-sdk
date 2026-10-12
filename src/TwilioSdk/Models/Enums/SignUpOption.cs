using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SignUpOption>))]
public sealed record SignUpOption : OpenStringEnum<SignUpOption>
{
    private SignUpOption(string value) : base(value)
    {
    }

    public static readonly SignUpOption OnlineWebForm = new("ONLINE_WEB_FORM");

    public static readonly SignUpOption Ivr = new("IVR");

    public static readonly SignUpOption Verbally = new("VERBALLY");

    public static readonly SignUpOption MobileAppOrDigitalKiosk = new("MOBILE_APP_OR_DIGITAL_KIOSK");

    public static readonly SignUpOption PaperForm = new("PAPER_FORM");

    public static readonly SignUpOption ShortcodeKeyword = new("SHORTCODE_KEYWORD");

    public static readonly SignUpOption OtherForm = new("OTHER_FORM");

    public TResult Match<TResult>(Func<TResult> onOnlineWebForm,
        Func<TResult> onIvr,
        Func<TResult> onVerbally,
        Func<TResult> onMobileAppOrDigitalKiosk,
        Func<TResult> onPaperForm,
        Func<TResult> onShortcodeKeyword,
        Func<TResult> onOtherForm,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnlineWebForm => onOnlineWebForm(),
            _ when this == Ivr => onIvr(),
            _ when this == Verbally => onVerbally(),
            _ when this == MobileAppOrDigitalKiosk => onMobileAppOrDigitalKiosk(),
            _ when this == PaperForm => onPaperForm(),
            _ when this == ShortcodeKeyword => onShortcodeKeyword(),
            _ when this == OtherForm => onOtherForm(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnlineWebForm,
        Action onIvr,
        Action onVerbally,
        Action onMobileAppOrDigitalKiosk,
        Action onPaperForm,
        Action onShortcodeKeyword,
        Action onOtherForm,
        Action<string> otherwise)
    {
        if (this == OnlineWebForm) onOnlineWebForm();
        else if (this == Ivr) onIvr();
        else if (this == Verbally) onVerbally();
        else if (this == MobileAppOrDigitalKiosk) onMobileAppOrDigitalKiosk();
        else if (this == PaperForm) onPaperForm();
        else if (this == ShortcodeKeyword) onShortcodeKeyword();
        else if (this == OtherForm) onOtherForm();
        else otherwise(Value);
    }
}
