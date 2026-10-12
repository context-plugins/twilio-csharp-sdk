using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// How the recording was created. Can be: <c>DialVerb</c>, <c>Conference</c>, <c>OutboundAPI</c>, <c>Trunking</c>, <c>RecordVerb</c>, <c>StartCallRecordingAPI</c>, <c>StartConferenceRecordingAPI</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConferenceRecordingEnumSource>))]
public sealed record ConferenceRecordingEnumSource : OpenStringEnum<ConferenceRecordingEnumSource>
{
    private ConferenceRecordingEnumSource(string value) : base(value)
    {
    }

    public static readonly ConferenceRecordingEnumSource DialVerb = new("DialVerb");

    public static readonly ConferenceRecordingEnumSource Conference = new("Conference");

    public static readonly ConferenceRecordingEnumSource OutboundApi = new("OutboundAPI");

    public static readonly ConferenceRecordingEnumSource Trunking = new("Trunking");

    public static readonly ConferenceRecordingEnumSource RecordVerb = new("RecordVerb");

    public static readonly ConferenceRecordingEnumSource StartCallRecordingApi = new("StartCallRecordingAPI");

    public static readonly ConferenceRecordingEnumSource StartConferenceRecordingApi = new(
        "StartConferenceRecordingAPI");

    public TResult Match<TResult>(Func<TResult> onDialVerb,
        Func<TResult> onConference,
        Func<TResult> onOutboundApi,
        Func<TResult> onTrunking,
        Func<TResult> onRecordVerb,
        Func<TResult> onStartCallRecordingApi,
        Func<TResult> onStartConferenceRecordingApi,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DialVerb => onDialVerb(),
            _ when this == Conference => onConference(),
            _ when this == OutboundApi => onOutboundApi(),
            _ when this == Trunking => onTrunking(),
            _ when this == RecordVerb => onRecordVerb(),
            _ when this == StartCallRecordingApi => onStartCallRecordingApi(),
            _ when this == StartConferenceRecordingApi => onStartConferenceRecordingApi(),
            _ => otherwise(Value)
        };

    public void Match(Action onDialVerb,
        Action onConference,
        Action onOutboundApi,
        Action onTrunking,
        Action onRecordVerb,
        Action onStartCallRecordingApi,
        Action onStartConferenceRecordingApi,
        Action<string> otherwise)
    {
        if (this == DialVerb) onDialVerb();
        else if (this == Conference) onConference();
        else if (this == OutboundApi) onOutboundApi();
        else if (this == Trunking) onTrunking();
        else if (this == RecordVerb) onRecordVerb();
        else if (this == StartCallRecordingApi) onStartCallRecordingApi();
        else if (this == StartConferenceRecordingApi) onStartConferenceRecordingApi();
        else otherwise(Value);
    }
}
