using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The messaging use case type for the RCS sender. Allowed values are <c>PROMOTIONAL</c>, <c>TRANSACTIONAL</c>, <c>OTP</c>, <c>MULTI_USE</c>. Defaults to <c>MULTI_USE</c> if not provided. Cannot be modified after launch.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UseCase>))]
public sealed record UseCase : OpenStringEnum<UseCase>
{
    private UseCase(string value) : base(value)
    {
    }

    public static readonly UseCase Promotional = new("PROMOTIONAL");

    public static readonly UseCase Transactional = new("TRANSACTIONAL");

    public static readonly UseCase Otp = new("OTP");

    public static readonly UseCase MultiUse = new("MULTI_USE");

    public TResult Match<TResult>(Func<TResult> onPromotional,
        Func<TResult> onTransactional,
        Func<TResult> onOtp,
        Func<TResult> onMultiUse,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Promotional => onPromotional(),
            _ when this == Transactional => onTransactional(),
            _ when this == Otp => onOtp(),
            _ when this == MultiUse => onMultiUse(),
            _ => otherwise(Value)
        };

    public void Match(Action onPromotional,
        Action onTransactional,
        Action onOtp,
        Action onMultiUse,
        Action<string> otherwise)
    {
        if (this == Promotional) onPromotional();
        else if (this == Transactional) onTransactional();
        else if (this == Otp) onOtp();
        else if (this == MultiUse) onMultiUse();
        else otherwise(Value);
    }
}
