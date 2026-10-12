using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VideoV1CompositionApi;

/// <summary>
/// The inputs of the DeleteComposition operation.
/// </summary>
public sealed record DeleteCompositionRequest
{
    /// <summary>
    /// The SID of the Composition resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CJ[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
