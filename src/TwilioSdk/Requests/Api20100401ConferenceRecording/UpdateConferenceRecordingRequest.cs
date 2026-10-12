using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401ConferenceRecording;

/// <summary>
/// The inputs of the UpdateConferenceRecording operation.
/// </summary>
public sealed record UpdateConferenceRecordingRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Conference Recording resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Conference SID that identifies the conference associated with the recording to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CF[0-9a-fA-F]{32}$")]
    public required string ConferenceSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Conference Recording resource to update. Use <c>Twilio.CURRENT</c> to reference the current active recording.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// The status of the recording. Can be: <c>processing</c>, <c>completed</c> and <c>absent</c>. For more detailed statuses on in-progress recordings, check out how to <see href="https://www.twilio.com/docs/voice/api/recording#update-a-recording-resource">Update a Recording Resource</see>.
    /// </summary>
    public required ConferenceRecordingEnumStatus Status { get; init; }

    /// <summary>
    /// Whether to record during a pause. Can be: <c>skip</c> or <c>silence</c> and the default is <c>silence</c>. <c>skip</c> does not record during the pause period, while <c>silence</c> will replace the actual audio of the call with silence during the pause period. This parameter only applies when setting <c>status</c> is set to <c>paused</c>.
    /// </summary>
    public string? PauseBehavior { get; init; }
}
