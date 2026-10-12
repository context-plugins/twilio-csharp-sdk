using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// When a brand is registered, TCR will attempt to verify the identity of the brand based on the supplied information.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BrandRegistrationsEnumIdentityStatus>))]
public sealed record BrandRegistrationsEnumIdentityStatus : OpenStringEnum<BrandRegistrationsEnumIdentityStatus>
{
    private BrandRegistrationsEnumIdentityStatus(string value) : base(value)
    {
    }

    public static readonly BrandRegistrationsEnumIdentityStatus SelfDeclared = new("SELF_DECLARED");

    public static readonly BrandRegistrationsEnumIdentityStatus Unverified = new("UNVERIFIED");

    public static readonly BrandRegistrationsEnumIdentityStatus Verified = new("VERIFIED");

    public static readonly BrandRegistrationsEnumIdentityStatus VettedVerified = new("VETTED_VERIFIED");

    public TResult Match<TResult>(Func<TResult> onSelfDeclared,
        Func<TResult> onUnverified,
        Func<TResult> onVerified,
        Func<TResult> onVettedVerified,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SelfDeclared => onSelfDeclared(),
            _ when this == Unverified => onUnverified(),
            _ when this == Verified => onVerified(),
            _ when this == VettedVerified => onVettedVerified(),
            _ => otherwise(Value)
        };

    public void Match(Action onSelfDeclared,
        Action onUnverified,
        Action onVerified,
        Action onVettedVerified,
        Action<string> otherwise)
    {
        if (this == SelfDeclared) onSelfDeclared();
        else if (this == Unverified) onUnverified();
        else if (this == Verified) onVerified();
        else if (this == VettedVerified) onVettedVerified();
        else otherwise(Value);
    }
}
