using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The new line type after the override
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OverriddenLineType>))]
public sealed record OverriddenLineType : OpenStringEnum<OverriddenLineType>
{
    private OverriddenLineType(string value) : base(value)
    {
    }

    public static readonly OverriddenLineType Mobile = new("mobile");

    public static readonly OverriddenLineType Landline = new("landline");

    public static readonly OverriddenLineType TollFree = new("tollFree");

    public static readonly OverriddenLineType FixedVoip = new("fixedVoip");

    public static readonly OverriddenLineType NonFixedVoip = new("nonFixedVoip");

    public static readonly OverriddenLineType Personal = new("personal");

    public static readonly OverriddenLineType Premium = new("premium");

    public static readonly OverriddenLineType Voicemail = new("voicemail");

    public static readonly OverriddenLineType SharedCost = new("sharedCost");

    public static readonly OverriddenLineType Uan = new("uan");

    public static readonly OverriddenLineType Pager = new("pager");

    public static readonly OverriddenLineType Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onMobile,
        Func<TResult> onLandline,
        Func<TResult> onTollFree,
        Func<TResult> onFixedVoip,
        Func<TResult> onNonFixedVoip,
        Func<TResult> onPersonal,
        Func<TResult> onPremium,
        Func<TResult> onVoicemail,
        Func<TResult> onSharedCost,
        Func<TResult> onUan,
        Func<TResult> onPager,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Mobile => onMobile(),
            _ when this == Landline => onLandline(),
            _ when this == TollFree => onTollFree(),
            _ when this == FixedVoip => onFixedVoip(),
            _ when this == NonFixedVoip => onNonFixedVoip(),
            _ when this == Personal => onPersonal(),
            _ when this == Premium => onPremium(),
            _ when this == Voicemail => onVoicemail(),
            _ when this == SharedCost => onSharedCost(),
            _ when this == Uan => onUan(),
            _ when this == Pager => onPager(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onMobile,
        Action onLandline,
        Action onTollFree,
        Action onFixedVoip,
        Action onNonFixedVoip,
        Action onPersonal,
        Action onPremium,
        Action onVoicemail,
        Action onSharedCost,
        Action onUan,
        Action onPager,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Mobile) onMobile();
        else if (this == Landline) onLandline();
        else if (this == TollFree) onTollFree();
        else if (this == FixedVoip) onFixedVoip();
        else if (this == NonFixedVoip) onNonFixedVoip();
        else if (this == Personal) onPersonal();
        else if (this == Premium) onPremium();
        else if (this == Voicemail) onVoicemail();
        else if (this == SharedCost) onSharedCost();
        else if (this == Uan) onUan();
        else if (this == Pager) onPager();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
