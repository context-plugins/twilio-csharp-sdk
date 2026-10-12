using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the Engagement. Can be: <c>active</c> or <c>ended</c>., The status of the Execution. Can be: <c>active</c> or <c>ended</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EngagementEnumStatus>))]
public sealed record EngagementEnumStatus : OpenStringEnum<EngagementEnumStatus>
{
    private EngagementEnumStatus(string value) : base(value)
    {
    }

    public static readonly EngagementEnumStatus Active = new("active");

    public static readonly EngagementEnumStatus Ended = new("ended");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onEnded, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Ended => onEnded(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onEnded, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Ended) onEnded();
        else otherwise(Value);
    }
}
