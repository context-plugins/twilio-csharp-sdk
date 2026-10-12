using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.InsightsV1CallApi;

/// <summary>
/// The inputs of the FetchCall2 operation.
/// </summary>
public sealed record FetchCall2Request
{
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
