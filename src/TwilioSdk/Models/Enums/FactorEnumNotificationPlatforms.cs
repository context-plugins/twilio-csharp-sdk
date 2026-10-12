using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FactorEnumNotificationPlatforms>))]
public sealed record FactorEnumNotificationPlatforms : OpenStringEnum<FactorEnumNotificationPlatforms>
{
    private FactorEnumNotificationPlatforms(string value) : base(value)
    {
    }

    public static readonly FactorEnumNotificationPlatforms Apn = new("apn");

    public static readonly FactorEnumNotificationPlatforms Fcm = new("fcm");

    public static readonly FactorEnumNotificationPlatforms None = new("none");

    public TResult Match<TResult>(Func<TResult> onApn,
        Func<TResult> onFcm,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Apn => onApn(),
            _ when this == Fcm => onFcm(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onApn, Action onFcm, Action onNone, Action<string> otherwise)
    {
        if (this == Apn) onApn();
        else if (this == Fcm) onFcm();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
