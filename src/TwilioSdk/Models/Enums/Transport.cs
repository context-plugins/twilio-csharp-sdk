using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Transport>))]
public sealed record Transport : OpenStringEnum<Transport>
{
    private Transport(string value) : base(value)
    {
    }

    public static readonly Transport Usb = new("usb");

    public static readonly Transport Nfc = new("nfc");

    public static readonly Transport Ble = new("ble");

    public static readonly Transport SmartCard = new("smart-card");

    public static readonly Transport Internal = new("internal");

    public static readonly Transport Hybrid = new("hybrid");

    public TResult Match<TResult>(Func<TResult> onUsb,
        Func<TResult> onNfc,
        Func<TResult> onBle,
        Func<TResult> onSmartCard,
        Func<TResult> onInternal,
        Func<TResult> onHybrid,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Usb => onUsb(),
            _ when this == Nfc => onNfc(),
            _ when this == Ble => onBle(),
            _ when this == SmartCard => onSmartCard(),
            _ when this == Internal => onInternal(),
            _ when this == Hybrid => onHybrid(),
            _ => otherwise(Value)
        };

    public void Match(Action onUsb,
        Action onNfc,
        Action onBle,
        Action onSmartCard,
        Action onInternal,
        Action onHybrid,
        Action<string> otherwise)
    {
        if (this == Usb) onUsb();
        else if (this == Nfc) onNfc();
        else if (this == Ble) onBle();
        else if (this == SmartCard) onSmartCard();
        else if (this == Internal) onInternal();
        else if (this == Hybrid) onHybrid();
        else otherwise(Value);
    }
}
