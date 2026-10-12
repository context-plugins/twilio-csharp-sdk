using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401AddOnResult;

/// <summary>
/// The inputs of the FetchRecordingAddOnResult operation.
/// </summary>
public sealed record FetchRecordingAddOnResultRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Recording AddOnResult resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the recording to which the result to fetch belongs.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RE[0-9a-fA-F]{32}$")]
    public required string ReferenceSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Recording AddOnResult resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^XR[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
