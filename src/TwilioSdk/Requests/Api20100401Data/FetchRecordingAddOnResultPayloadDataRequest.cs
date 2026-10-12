using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Data;

/// <summary>
/// The inputs of the FetchRecordingAddOnResultPayloadData operation.
/// </summary>
public sealed record FetchRecordingAddOnResultPayloadDataRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Recording AddOnResult Payload resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the recording to which the AddOnResult resource that contains the payload to fetch belongs.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RE[0-9a-fA-F]{32}$")]
    public required string ReferenceSid { get; init; }

    /// <summary>
    /// The SID of the AddOnResult to which the payload to fetch belongs.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^XR[0-9a-fA-F]{32}$")]
    public required string AddOnResultSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Recording AddOnResult Payload resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^XH[0-9a-fA-F]{32}$")]
    public required string PayloadSid { get; init; }
}
