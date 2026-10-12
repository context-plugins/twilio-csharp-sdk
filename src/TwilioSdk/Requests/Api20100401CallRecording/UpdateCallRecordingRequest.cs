using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401CallRecording;

/// <summary>
/// The inputs of the UpdateCallRecording operation.
/// </summary>
public sealed record UpdateCallRecordingRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Recording resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The <see href="https://www.twilio.com/docs/voice/api/call-resource">Call</see> SID of the resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string CallSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Recording resource to update.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// The status of the recording. Can be: <c>processing</c>, <c>completed</c> and <c>absent</c>. For more detailed statuses on in-progress recordings, check out how to <see href="https://www.twilio.com/docs/voice/api/recording#update-a-recording-resource">Update a Recording Resource</see>.
    /// </summary>
    public required CallRecordingEnumStatus Status { get; init; }

    /// <summary>
    /// Whether to record during a pause. Can be: <c>skip</c> or <c>silence</c> and the default is <c>silence</c>. <c>skip</c> does not record during the pause period, while <c>silence</c> will replace the actual audio of the call with silence during the pause period. This parameter only applies when setting <c>status</c> is set to <c>paused</c>.
    /// </summary>
    public string? PauseBehavior { get; init; }
}
