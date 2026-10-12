using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.Api20100401Payload;

/// <summary>
/// The inputs of the ListRecordingAddOnResultPayload operation.
/// </summary>
public sealed record ListRecordingAddOnResultPayloadRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Recording AddOnResult Payload resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the recording to which the AddOnResult resource that contains the payloads to read belongs.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RE[0-9a-fA-F]{32}$")]
    public required string ReferenceSid { get; init; }

    /// <summary>
    /// The SID of the AddOnResult to which the payloads to read belongs.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^XR[0-9a-fA-F]{32}$")]
    public required string AddOnResultSid { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 1000.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public long? PageSize { get; init; }

    /// <summary>
    /// The page index. This value is simply for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token. This is provided by the API.
    /// </summary>
    public string? PageToken { get; init; }
}
