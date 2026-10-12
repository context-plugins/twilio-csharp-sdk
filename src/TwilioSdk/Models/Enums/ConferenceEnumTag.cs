using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ConferenceEnumTag>))]
public sealed record ConferenceEnumTag : OpenStringEnum<ConferenceEnumTag>
{
    private ConferenceEnumTag(string value) : base(value)
    {
    }

    public static readonly ConferenceEnumTag InvalidRequestedRegion = new("invalid_requested_region");

    public static readonly ConferenceEnumTag DuplicateIdentity = new("duplicate_identity");

    public static readonly ConferenceEnumTag StartFailure = new("start_failure");

    public static readonly ConferenceEnumTag RegionConfigurationIssues = new("region_configuration_issues");

    public static readonly ConferenceEnumTag QualityWarnings = new("quality_warnings");

    public static readonly ConferenceEnumTag ParticipantBehaviorIssues = new("participant_behavior_issues");

    public static readonly ConferenceEnumTag HighPacketLoss = new("high_packet_loss");

    public static readonly ConferenceEnumTag HighJitter = new("high_jitter");

    public static readonly ConferenceEnumTag HighLatency = new("high_latency");

    public static readonly ConferenceEnumTag LowMos = new("low_mos");

    public static readonly ConferenceEnumTag DetectedSilence = new("detected_silence");

    public static readonly ConferenceEnumTag NoConcurrentParticipants = new("no_concurrent_participants");

    public TResult Match<TResult>(Func<TResult> onInvalidRequestedRegion,
        Func<TResult> onDuplicateIdentity,
        Func<TResult> onStartFailure,
        Func<TResult> onRegionConfigurationIssues,
        Func<TResult> onQualityWarnings,
        Func<TResult> onParticipantBehaviorIssues,
        Func<TResult> onHighPacketLoss,
        Func<TResult> onHighJitter,
        Func<TResult> onHighLatency,
        Func<TResult> onLowMos,
        Func<TResult> onDetectedSilence,
        Func<TResult> onNoConcurrentParticipants,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvalidRequestedRegion => onInvalidRequestedRegion(),
            _ when this == DuplicateIdentity => onDuplicateIdentity(),
            _ when this == StartFailure => onStartFailure(),
            _ when this == RegionConfigurationIssues => onRegionConfigurationIssues(),
            _ when this == QualityWarnings => onQualityWarnings(),
            _ when this == ParticipantBehaviorIssues => onParticipantBehaviorIssues(),
            _ when this == HighPacketLoss => onHighPacketLoss(),
            _ when this == HighJitter => onHighJitter(),
            _ when this == HighLatency => onHighLatency(),
            _ when this == LowMos => onLowMos(),
            _ when this == DetectedSilence => onDetectedSilence(),
            _ when this == NoConcurrentParticipants => onNoConcurrentParticipants(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalidRequestedRegion,
        Action onDuplicateIdentity,
        Action onStartFailure,
        Action onRegionConfigurationIssues,
        Action onQualityWarnings,
        Action onParticipantBehaviorIssues,
        Action onHighPacketLoss,
        Action onHighJitter,
        Action onHighLatency,
        Action onLowMos,
        Action onDetectedSilence,
        Action onNoConcurrentParticipants,
        Action<string> otherwise)
    {
        if (this == InvalidRequestedRegion) onInvalidRequestedRegion();
        else if (this == DuplicateIdentity) onDuplicateIdentity();
        else if (this == StartFailure) onStartFailure();
        else if (this == RegionConfigurationIssues) onRegionConfigurationIssues();
        else if (this == QualityWarnings) onQualityWarnings();
        else if (this == ParticipantBehaviorIssues) onParticipantBehaviorIssues();
        else if (this == HighPacketLoss) onHighPacketLoss();
        else if (this == HighJitter) onHighJitter();
        else if (this == HighLatency) onHighLatency();
        else if (this == LowMos) onLowMos();
        else if (this == DetectedSilence) onDetectedSilence();
        else if (this == NoConcurrentParticipants) onNoConcurrentParticipants();
        else otherwise(Value);
    }
}
