using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The type of push-notification service the credential is for. Can be: <c>fcm</c>, <c>gcm</c>, or <c>apn</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CredentialEnumPushType>))]
public sealed record CredentialEnumPushType : OpenStringEnum<CredentialEnumPushType>
{
    private CredentialEnumPushType(string value) : base(value)
    {
    }

    public static readonly CredentialEnumPushType Apn = new("apn");

    public static readonly CredentialEnumPushType Gcm = new("gcm");

    public static readonly CredentialEnumPushType Fcm = new("fcm");

    public TResult Match<TResult>(Func<TResult> onApn,
        Func<TResult> onGcm,
        Func<TResult> onFcm,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Apn => onApn(),
            _ when this == Gcm => onGcm(),
            _ when this == Fcm => onFcm(),
            _ => otherwise(Value)
        };

    public void Match(Action onApn, Action onGcm, Action onFcm, Action<string> otherwise)
    {
        if (this == Apn) onApn();
        else if (this == Gcm) onGcm();
        else if (this == Fcm) onFcm();
        else otherwise(Value);
    }
}
