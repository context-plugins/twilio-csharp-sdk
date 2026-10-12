using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The reason why a conference ended. When a conference is in progress, will be <c>null</c>. When conference is completed, can be: <c>conference-ended-via-api</c>, <c>participant-with-end-conference-on-exit-left</c>, <c>participant-with-end-conference-on-exit-kicked</c>, <c>last-participant-kicked</c>, or <c>last-participant-left</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConferenceEnumReasonConferenceEnded>))]
public sealed record ConferenceEnumReasonConferenceEnded : OpenStringEnum<ConferenceEnumReasonConferenceEnded>
{
    private ConferenceEnumReasonConferenceEnded(string value) : base(value)
    {
    }

    public static readonly ConferenceEnumReasonConferenceEnded ConferenceEndedViaApi = new("conference-ended-via-api");

    public static readonly ConferenceEnumReasonConferenceEnded ParticipantWithEndConferenceOnExitLeft = new(
        "participant-with-end-conference-on-exit-left");

    public static readonly ConferenceEnumReasonConferenceEnded ParticipantWithEndConferenceOnExitKicked = new(
        "participant-with-end-conference-on-exit-kicked");

    public static readonly ConferenceEnumReasonConferenceEnded LastParticipantKicked = new("last-participant-kicked");

    public static readonly ConferenceEnumReasonConferenceEnded LastParticipantLeft = new("last-participant-left");

    public TResult Match<TResult>(Func<TResult> onConferenceEndedViaApi,
        Func<TResult> onParticipantWithEndConferenceOnExitLeft,
        Func<TResult> onParticipantWithEndConferenceOnExitKicked,
        Func<TResult> onLastParticipantKicked,
        Func<TResult> onLastParticipantLeft,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConferenceEndedViaApi => onConferenceEndedViaApi(),
            _ when this == ParticipantWithEndConferenceOnExitLeft => onParticipantWithEndConferenceOnExitLeft(),
            _ when this == ParticipantWithEndConferenceOnExitKicked => onParticipantWithEndConferenceOnExitKicked(),
            _ when this == LastParticipantKicked => onLastParticipantKicked(),
            _ when this == LastParticipantLeft => onLastParticipantLeft(),
            _ => otherwise(Value)
        };

    public void Match(Action onConferenceEndedViaApi,
        Action onParticipantWithEndConferenceOnExitLeft,
        Action onParticipantWithEndConferenceOnExitKicked,
        Action onLastParticipantKicked,
        Action onLastParticipantLeft,
        Action<string> otherwise)
    {
        if (this == ConferenceEndedViaApi) onConferenceEndedViaApi();
        else if (this == ParticipantWithEndConferenceOnExitLeft) onParticipantWithEndConferenceOnExitLeft();
        else if (this == ParticipantWithEndConferenceOnExitKicked) onParticipantWithEndConferenceOnExitKicked();
        else if (this == LastParticipantKicked) onLastParticipantKicked();
        else if (this == LastParticipantLeft) onLastParticipantLeft();
        else otherwise(Value);
    }
}
