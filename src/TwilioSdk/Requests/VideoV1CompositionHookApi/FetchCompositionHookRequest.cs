using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VideoV1CompositionHookApi;

/// <summary>
/// The inputs of the FetchCompositionHook operation.
/// </summary>
public sealed record FetchCompositionHookRequest
{
    /// <summary>
    /// The SID of the CompositionHook resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^HK[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
