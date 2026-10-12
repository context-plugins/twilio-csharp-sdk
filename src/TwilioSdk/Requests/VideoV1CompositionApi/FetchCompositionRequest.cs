using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VideoV1CompositionApi;

/// <summary>
/// The inputs of the FetchComposition operation.
/// </summary>
public sealed record FetchCompositionRequest
{
    /// <summary>
    /// The SID of the Composition resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CJ[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
