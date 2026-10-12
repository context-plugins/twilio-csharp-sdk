using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Member;

/// <summary>
/// The inputs of the FetchMember operation.
/// </summary>
public sealed record FetchMemberRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Member resource(s) to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the Queue in which to find the members to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^QU[0-9a-fA-F]{32}$")]
    public required string QueueSid { get; init; }

    /// <summary>
    /// The <see href="https://www.twilio.com/docs/voice/api/call-resource">Call</see> SID of the resource(s) to fetch.
    /// </summary>
    public required string CallSid { get; init; }
}
