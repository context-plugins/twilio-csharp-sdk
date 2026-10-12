using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1InteractionApi;

/// <summary>
/// The inputs of the FetchInteraction2 operation.
/// </summary>
public sealed record FetchInteraction2Request
{
    /// <summary>
    /// The SID of the Interaction resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KD[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
