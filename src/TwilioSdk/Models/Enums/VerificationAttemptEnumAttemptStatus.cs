using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<VerificationAttemptEnumAttemptStatus>))]
public sealed record VerificationAttemptEnumAttemptStatus : OpenStringEnum<VerificationAttemptEnumAttemptStatus>
{
    private VerificationAttemptEnumAttemptStatus(string value) : base(value)
    {
    }

    public static readonly VerificationAttemptEnumAttemptStatus Confirmed = new("confirmed");

    public static readonly VerificationAttemptEnumAttemptStatus Unconfirmed = new("unconfirmed");

    public static readonly VerificationAttemptEnumAttemptStatus Expired = new("expired");

    public TResult Match<TResult>(Func<TResult> onConfirmed,
        Func<TResult> onUnconfirmed,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Confirmed => onConfirmed(),
            _ when this == Unconfirmed => onUnconfirmed(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onConfirmed, Action onUnconfirmed, Action onExpired, Action<string> otherwise)
    {
        if (this == Confirmed) onConfirmed();
        else if (this == Unconfirmed) onUnconfirmed();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
