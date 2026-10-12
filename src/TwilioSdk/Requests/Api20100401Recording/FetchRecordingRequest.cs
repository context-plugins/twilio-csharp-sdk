using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Recording;

/// <summary>
/// The inputs of the FetchRecording operation.
/// </summary>
public sealed record FetchRecordingRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Recording resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Recording resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RE[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// A boolean parameter indicating whether to retrieve soft deleted recordings or not. Recordings metadata are kept after deletion for a retention period of 40 days.
    /// </summary>
    public bool? IncludeSoftDeleted { get; init; }
}
