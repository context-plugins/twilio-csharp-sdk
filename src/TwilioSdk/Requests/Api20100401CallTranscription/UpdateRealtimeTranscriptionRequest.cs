using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401CallTranscription;

/// <summary>
/// The inputs of the UpdateRealtimeTranscription operation.
/// </summary>
public sealed record UpdateRealtimeTranscriptionRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created this Transcription resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/voice/api/call-resource">Call</see> the Transcription resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string CallSid { get; init; }

    /// <summary>
    /// The SID of the Transcription resource, or the <c>name</c> used when creating the resource
    /// </summary>
    public required string Sid { get; init; }

    public required RealtimeTranscriptionEnumUpdateStatus Status { get; init; }
}
