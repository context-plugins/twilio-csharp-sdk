using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status - one of <c>stopped</c>, <c>in-progress</c>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SiprecEnumStatus>))]
public sealed record SiprecEnumStatus : OpenStringEnum<SiprecEnumStatus>
{
    private SiprecEnumStatus(string value) : base(value)
    {
    }

    public static readonly SiprecEnumStatus InProgress = new("in-progress");

    public static readonly SiprecEnumStatus Stopped = new("stopped");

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
