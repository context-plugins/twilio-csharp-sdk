using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401ConferenceRecording;

/// <summary>
/// The inputs of the DeleteConferenceRecording operation.
/// </summary>
public sealed record DeleteConferenceRecordingRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Conference Recording resources to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Conference SID that identifies the conference associated with the recording to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CF[0-9a-fA-F]{32}$")]
    public required string ConferenceSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Conference Recording resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RE[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
