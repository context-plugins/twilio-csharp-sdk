using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Reason for the Challenge to be in certain <c>status</c>. One of <c>none</c>, <c>not_needed</c> or <c>not_requested</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChallengeEnumChallengeReasons>))]
public sealed record ChallengeEnumChallengeReasons : OpenStringEnum<ChallengeEnumChallengeReasons>
{
    private ChallengeEnumChallengeReasons(string value) : base(value)
    {
    }

    public static readonly ChallengeEnumChallengeReasons None = new("none");

    public static readonly ChallengeEnumChallengeReasons NotNeeded = new("not_needed");

    public static readonly ChallengeEnumChallengeReasons NotRequested = new("not_requested");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onNotNeeded,
        Func<TResult> onNotRequested,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == NotNeeded => onNotNeeded(),
            _ when this == NotRequested => onNotRequested(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onNotNeeded, Action onNotRequested, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == NotNeeded) onNotNeeded();
        else if (this == NotRequested) onNotRequested();
        else otherwise(Value);
    }
}
