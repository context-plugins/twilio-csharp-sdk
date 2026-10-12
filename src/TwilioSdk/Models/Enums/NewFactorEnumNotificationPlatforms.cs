using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<NewFactorEnumNotificationPlatforms>))]
public sealed record NewFactorEnumNotificationPlatforms : OpenStringEnum<NewFactorEnumNotificationPlatforms>
{
    private NewFactorEnumNotificationPlatforms(string value) : base(value)
    {
    }

    public static readonly NewFactorEnumNotificationPlatforms Apn = new("apn");

    public static readonly NewFactorEnumNotificationPlatforms Fcm = new("fcm");

    public static readonly NewFactorEnumNotificationPlatforms None = new("none");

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
