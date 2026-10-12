using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401RecordingTranscription;

/// <summary>
/// The inputs of the DeleteRecordingTranscription operation.
/// </summary>
public sealed record DeleteRecordingTranscriptionRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Transcription resources to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/voice/api/recording">Recording</see> that created the transcription to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RE[0-9a-fA-F]{32}$")]
    public required string RecordingSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Transcription resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^TR[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
