using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Contentv1ApprovalFetch;

/// <summary>
/// The inputs of the FetchApprovalFetch operation.
/// </summary>
public sealed record FetchApprovalFetchRequest
{
    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Content resource whose approval information to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^HX[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
