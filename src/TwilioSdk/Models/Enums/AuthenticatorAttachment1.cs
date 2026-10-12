using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AuthenticatorAttachment1>))]
public sealed record AuthenticatorAttachment1 : OpenStringEnum<AuthenticatorAttachment1>
{
    private AuthenticatorAttachment1(string value) : base(value)
    {
    }

    public static readonly AuthenticatorAttachment1 Platform = new("platform");

    public static readonly AuthenticatorAttachment1 CrossPlatform = new("cross-platform");

    public static readonly AuthenticatorAttachment1 Any = new("any");

    public TResult Match<TResult>(Func<TResult> onPlatform,
        Func<TResult> onCrossPlatform,
        Func<TResult> onAny,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Platform => onPlatform(),
            _ when this == CrossPlatform => onCrossPlatform(),
            _ when this == Any => onAny(),
            _ => otherwise(Value)
        };

    public void Match(Action onPlatform, Action onCrossPlatform, Action onAny, Action<string> otherwise)
    {
        if (this == Platform) onPlatform();
        else if (this == CrossPlatform) onCrossPlatform();
        else if (this == Any) onAny();
        else otherwise(Value);
    }
}
