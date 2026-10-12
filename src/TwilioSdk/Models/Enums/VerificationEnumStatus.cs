using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the verification. Can be: <c>pending</c>, <c>approved</c>, <c>canceled</c>, <c>max_attempts_reached</c>, <c>deleted</c>, <c>failed</c> or <c>expired</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VerificationEnumStatus>))]
public sealed record VerificationEnumStatus : OpenStringEnum<VerificationEnumStatus>
{
    private VerificationEnumStatus(string value) : base(value)
    {
    }

    public static readonly VerificationEnumStatus Canceled = new("canceled");

    public static readonly VerificationEnumStatus Approved = new("approved");

    public TResult Match<TResult>(Func<TResult> onCanceled,
        Func<TResult> onApproved,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Canceled => onCanceled(),
            _ when this == Approved => onApproved(),
            _ => otherwise(Value)
        };

    public void Match(Action onCanceled, Action onApproved, Action<string> otherwise)
    {
        if (this == Canceled) onCanceled();
        else if (this == Approved) onApproved();
        else otherwise(Value);
    }
}
