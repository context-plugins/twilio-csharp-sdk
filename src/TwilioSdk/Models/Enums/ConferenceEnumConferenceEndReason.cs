using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ConferenceEnumConferenceEndReason>))]
public sealed record ConferenceEnumConferenceEndReason : OpenStringEnum<ConferenceEnumConferenceEndReason>
{
    private ConferenceEnumConferenceEndReason(string value) : base(value)
    {
    }

    public static readonly ConferenceEnumConferenceEndReason LastParticipantLeft = new("last_participant_left");

    public static readonly ConferenceEnumConferenceEndReason ConferenceEndedViaApi = new("conference_ended_via_api");

    public static readonly ConferenceEnumConferenceEndReason ParticipantWithEndConferenceOnExitLeft = new(
        "participant_with_end_conference_on_exit_left");

    public static readonly ConferenceEnumConferenceEndReason LastParticipantKicked = new("last_participant_kicked");

    public static readonly ConferenceEnumConferenceEndReason ParticipantWithEndConferenceOnExitKicked = new(
        "participant_with_end_conference_on_exit_kicked");

    public TResult Match<TResult>(Func<TResult> onLastParticipantLeft,
        Func<TResult> onConferenceEndedViaApi,
        Func<TResult> onParticipantWithEndConferenceOnExitLeft,
        Func<TResult> onLastParticipantKicked,
        Func<TResult> onParticipantWithEndConferenceOnExitKicked,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LastParticipantLeft => onLastParticipantLeft(),
            _ when this == ConferenceEndedViaApi => onConferenceEndedViaApi(),
            _ when this == ParticipantWithEndConferenceOnExitLeft => onParticipantWithEndConferenceOnExitLeft(),
            _ when this == LastParticipantKicked => onLastParticipantKicked(),
            _ when this == ParticipantWithEndConferenceOnExitKicked => onParticipantWithEndConferenceOnExitKicked(),
            _ => otherwise(Value)
        };

    public void Match(Action onLastParticipantLeft,
        Action onConferenceEndedViaApi,
        Action onParticipantWithEndConferenceOnExitLeft,
        Action onLastParticipantKicked,
        Action onParticipantWithEndConferenceOnExitKicked,
        Action<string> otherwise)
    {
        if (this == LastParticipantLeft) onLastParticipantLeft();
        else if (this == ConferenceEndedViaApi) onConferenceEndedViaApi();
        else if (this == ParticipantWithEndConferenceOnExitLeft) onParticipantWithEndConferenceOnExitLeft();
        else if (this == LastParticipantKicked) onLastParticipantKicked();
        else if (this == ParticipantWithEndConferenceOnExitKicked) onParticipantWithEndConferenceOnExitKicked();
        else otherwise(Value);
    }
}
