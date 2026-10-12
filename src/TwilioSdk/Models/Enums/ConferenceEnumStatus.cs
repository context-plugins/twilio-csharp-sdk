using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of this conference. Can be: <c>init</c>, <c>in-progress</c>, or <c>completed</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConferenceEnumStatus>))]
public sealed record ConferenceEnumStatus : OpenStringEnum<ConferenceEnumStatus>
{
    private ConferenceEnumStatus(string value) : base(value)
    {
    }

    public static readonly ConferenceEnumStatus Init = new("init");

    public static readonly ConferenceEnumStatus InProgress = new("in-progress");

    public static readonly ConferenceEnumStatus Completed = new("completed");

    public TResult Match<TResult>(Func<TResult> onInit,
        Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Init => onInit(),
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onInit, Action onInProgress, Action onCompleted, Action<string> otherwise)
    {
        if (this == Init) onInit();
        else if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
