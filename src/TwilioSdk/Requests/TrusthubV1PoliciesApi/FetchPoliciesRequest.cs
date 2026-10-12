using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TrusthubV1PoliciesApi;

/// <summary>
/// The inputs of the FetchPolicies operation.
/// </summary>
public sealed record FetchPoliciesRequest
{
    /// <summary>
    /// The unique string that identifies the Policy resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RN[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
