using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ConferenceEnumConferenceStatus>))]
public sealed record ConferenceEnumConferenceStatus : OpenStringEnum<ConferenceEnumConferenceStatus>
{
    private ConferenceEnumConferenceStatus(string value) : base(value)
    {
    }

    public static readonly ConferenceEnumConferenceStatus InProgress = new("in_progress");

    public static readonly ConferenceEnumConferenceStatus NotStarted = new("not_started");

    public static readonly ConferenceEnumConferenceStatus Completed = new("completed");

    public static readonly ConferenceEnumConferenceStatus SummaryTimeout = new("summary_timeout");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onNotStarted,
        Func<TResult> onCompleted,
        Func<TResult> onSummaryTimeout,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == NotStarted => onNotStarted(),
            _ when this == Completed => onCompleted(),
            _ when this == SummaryTimeout => onSummaryTimeout(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onNotStarted,
        Action onCompleted,
        Action onSummaryTimeout,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == NotStarted) onNotStarted();
        else if (this == Completed) onCompleted();
        else if (this == SummaryTimeout) onSummaryTimeout();
        else otherwise(Value);
    }
}
