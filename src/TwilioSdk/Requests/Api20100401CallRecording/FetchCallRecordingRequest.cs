using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401CallRecording;

/// <summary>
/// The inputs of the FetchCallRecording operation.
/// </summary>
public sealed record FetchCallRecordingRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Recording resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The <see href="https://www.twilio.com/docs/voice/api/call-resource">Call</see> SID of the resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string CallSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Recording resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RE[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
