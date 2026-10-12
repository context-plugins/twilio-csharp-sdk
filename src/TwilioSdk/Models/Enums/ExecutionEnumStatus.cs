using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the Execution. Can be: <c>active</c> or <c>ended</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExecutionEnumStatus>))]
public sealed record ExecutionEnumStatus : OpenStringEnum<ExecutionEnumStatus>
{
    private ExecutionEnumStatus(string value) : base(value)
    {
    }

    public static readonly ExecutionEnumStatus Active = new("active");

    public static readonly ExecutionEnumStatus Ended = new("ended");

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
