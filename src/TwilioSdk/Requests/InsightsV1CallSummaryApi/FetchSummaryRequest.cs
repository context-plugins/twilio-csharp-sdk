using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.InsightsV1CallSummaryApi;

/// <summary>
/// The inputs of the FetchSummary operation.
/// </summary>
public sealed record FetchSummaryRequest
{
    /// <summary>
    /// The unique SID identifier of the Call.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string CallSid { get; init; }

    /// <summary>
    /// The Processing State of this Call Summary. One of <c>complete</c>, <c>partial</c> or <c>all</c>.
    /// </summary>
    public SummaryEnumProcessingState? ProcessingState { get; init; }
}
