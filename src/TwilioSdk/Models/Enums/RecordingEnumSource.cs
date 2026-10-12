using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// How the recording was created. Can be: <c>DialVerb</c>, <c>Conference</c>, <c>OutboundAPI</c>, <c>Trunking</c>, <c>RecordVerb</c>, <c>StartCallRecordingAPI</c>, and <c>StartConferenceRecordingAPI</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecordingEnumSource>))]
public sealed record RecordingEnumSource : OpenStringEnum<RecordingEnumSource>
{
    private RecordingEnumSource(string value) : base(value)
    {
    }

    public static readonly RecordingEnumSource DialVerb = new("DialVerb");

    public static readonly RecordingEnumSource Conference = new("Conference");

    public static readonly RecordingEnumSource OutboundApi = new("OutboundAPI");

    public static readonly RecordingEnumSource Trunking = new("Trunking");

    public static readonly RecordingEnumSource RecordVerb = new("RecordVerb");

    public static readonly RecordingEnumSource StartCallRecordingApi = new("StartCallRecordingAPI");

    public static readonly RecordingEnumSource StartConferenceRecordingApi = new("StartConferenceRecordingAPI");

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
