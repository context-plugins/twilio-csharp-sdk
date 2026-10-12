using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.InsightsV1Annotation;

/// <summary>
/// The inputs of the FetchAnnotation operation.
/// </summary>
public sealed record FetchAnnotationRequest
{
    /// <summary>
    /// The unique SID identifier of the Call.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string CallSid { get; init; }
}
