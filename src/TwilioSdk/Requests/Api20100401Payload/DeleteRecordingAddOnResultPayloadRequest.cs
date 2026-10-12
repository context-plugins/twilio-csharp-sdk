using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Payload;

/// <summary>
/// The inputs of the DeleteRecordingAddOnResultPayload operation.
/// </summary>
public sealed record DeleteRecordingAddOnResultPayloadRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Recording AddOnResult Payload resources to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the recording to which the AddOnResult resource that contains the payloads to delete belongs.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RE[0-9a-fA-F]{32}$")]
    public required string ReferenceSid { get; init; }

    /// <summary>
    /// The SID of the AddOnResult to which the payloads to delete belongs.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^XR[0-9a-fA-F]{32}$")]
    public required string AddOnResultSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Recording AddOnResult Payload resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^XH[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
