using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// A string that indicates the mechanism by which the WebAuthn implementation is attached to the authenticator at the time the associated
/// <c>navigator.credentials.create()</c> or <c>navigator.credentials.get()</c> call completes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticatorAttachment>))]
public sealed record AuthenticatorAttachment : OpenStringEnum<AuthenticatorAttachment>
{
    private AuthenticatorAttachment(string value) : base(value)
    {
    }

    public static readonly AuthenticatorAttachment Platform = new("platform");

    public static readonly AuthenticatorAttachment CrossPlatform = new("cross-platform");

    public TResult Match<TResult>(Func<TResult> onPlatform,
        Func<TResult> onCrossPlatform,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Platform => onPlatform(),
            _ when this == CrossPlatform => onCrossPlatform(),
            _ => otherwise(Value)
        };

    public void Match(Action onPlatform, Action onCrossPlatform, Action<string> otherwise)
    {
        if (this == Platform) onPlatform();
        else if (this == CrossPlatform) onCrossPlatform();
        else otherwise(Value);
    }
}
