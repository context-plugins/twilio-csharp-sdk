using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the Stream. Possible values are <c>stopped</c> and <c>in-progress</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StreamEnumStatus>))]
public sealed record StreamEnumStatus : OpenStringEnum<StreamEnumStatus>
{
    private StreamEnumStatus(string value) : base(value)
    {
    }

    public static readonly StreamEnumStatus InProgress = new("in-progress");

    public static readonly StreamEnumStatus Stopped = new("stopped");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onStopped, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
