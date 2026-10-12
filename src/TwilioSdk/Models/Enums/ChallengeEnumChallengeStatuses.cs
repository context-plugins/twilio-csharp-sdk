using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The Status of this Challenge. One of <c>pending</c>, <c>expired</c>, <c>approved</c> or <c>denied</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChallengeEnumChallengeStatuses>))]
public sealed record ChallengeEnumChallengeStatuses : OpenStringEnum<ChallengeEnumChallengeStatuses>
{
    private ChallengeEnumChallengeStatuses(string value) : base(value)
    {
    }

    public static readonly ChallengeEnumChallengeStatuses Pending = new("pending");

    public static readonly ChallengeEnumChallengeStatuses Expired = new("expired");

    public static readonly ChallengeEnumChallengeStatuses Approved = new("approved");

    public static readonly ChallengeEnumChallengeStatuses Denied = new("denied");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onExpired,
        Func<TResult> onApproved,
        Func<TResult> onDenied,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Expired => onExpired(),
            _ when this == Approved => onApproved(),
            _ when this == Denied => onDenied(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onExpired, Action onApproved, Action onDenied, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Expired) onExpired();
        else if (this == Approved) onApproved();
        else if (this == Denied) onDenied();
        else otherwise(Value);
    }
}
