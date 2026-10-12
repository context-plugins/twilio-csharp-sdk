using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ConferenceParticipantEnumCallStatus>))]
public sealed record ConferenceParticipantEnumCallStatus : OpenStringEnum<ConferenceParticipantEnumCallStatus>
{
    private ConferenceParticipantEnumCallStatus(string value) : base(value)
    {
    }

    public static readonly ConferenceParticipantEnumCallStatus Answered = new("answered");

    public static readonly ConferenceParticipantEnumCallStatus Completed = new("completed");

    public static readonly ConferenceParticipantEnumCallStatus Busy = new("busy");

    public static readonly ConferenceParticipantEnumCallStatus Fail = new("fail");

    public static readonly ConferenceParticipantEnumCallStatus Noanswer = new("noanswer");

    public static readonly ConferenceParticipantEnumCallStatus Ringing = new("ringing");

    public static readonly ConferenceParticipantEnumCallStatus Canceled = new("canceled");

    public TResult Match<TResult>(Func<TResult> onAnswered,
        Func<TResult> onCompleted,
        Func<TResult> onBusy,
        Func<TResult> onFail,
        Func<TResult> onNoanswer,
        Func<TResult> onRinging,
        Func<TResult> onCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Answered => onAnswered(),
            _ when this == Completed => onCompleted(),
            _ when this == Busy => onBusy(),
            _ when this == Fail => onFail(),
            _ when this == Noanswer => onNoanswer(),
            _ when this == Ringing => onRinging(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnswered,
        Action onCompleted,
        Action onBusy,
        Action onFail,
        Action onNoanswer,
        Action onRinging,
        Action onCanceled,
        Action<string> otherwise)
    {
        if (this == Answered) onAnswered();
        else if (this == Completed) onCompleted();
        else if (this == Busy) onBusy();
        else if (this == Fail) onFail();
        else if (this == Noanswer) onNoanswer();
        else if (this == Ringing) onRinging();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
