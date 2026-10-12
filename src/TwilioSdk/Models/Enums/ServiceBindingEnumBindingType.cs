using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The push technology to use for the Binding. Can be: <c>apn</c>, <c>gcm</c>, <c>fcm</c>, or <c>twilsock</c>.  See <see href="https://www.twilio.com/docs/chat/push-notification-configuration">push notification configuration</see> for more info.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceBindingEnumBindingType>))]
public sealed record ServiceBindingEnumBindingType : OpenStringEnum<ServiceBindingEnumBindingType>
{
    private ServiceBindingEnumBindingType(string value) : base(value)
    {
    }

    public static readonly ServiceBindingEnumBindingType Apn = new("apn");

    public static readonly ServiceBindingEnumBindingType Gcm = new("gcm");

    public static readonly ServiceBindingEnumBindingType Fcm = new("fcm");

    public static readonly ServiceBindingEnumBindingType Twilsock = new("twilsock");

    public TResult Match<TResult>(Func<TResult> onApn,
        Func<TResult> onGcm,
        Func<TResult> onFcm,
        Func<TResult> onTwilsock,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Apn => onApn(),
            _ when this == Gcm => onGcm(),
            _ when this == Fcm => onFcm(),
            _ when this == Twilsock => onTwilsock(),
            _ => otherwise(Value)
        };

    public void Match(Action onApn, Action onGcm, Action onFcm, Action onTwilsock, Action<string> otherwise)
    {
        if (this == Apn) onApn();
        else if (this == Gcm) onGcm();
        else if (this == Fcm) onFcm();
        else if (this == Twilsock) onTwilsock();
        else otherwise(Value);
    }
}
