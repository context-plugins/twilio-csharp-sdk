using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.Api20100401Participant;

/// <summary>
/// The inputs of the ListParticipant operation.
/// </summary>
public sealed record ListParticipantRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Participant resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the conference with the participants to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CF[0-9a-fA-F]{32}$")]
    public required string ConferenceSid { get; init; }

    /// <summary>
    /// Whether to return only participants that are muted. Can be: <c>true</c> or <c>false</c>.
    /// </summary>
    public bool? Muted { get; init; }

    /// <summary>
    /// Whether to return only participants that are on hold. Can be: <c>true</c> or <c>false</c>.
    /// </summary>
    public bool? Hold { get; init; }

    /// <summary>
    /// Whether to return only participants who are coaching another call. Can be: <c>true</c> or <c>false</c>.
    /// </summary>
    public bool? Coaching { get; init; }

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
