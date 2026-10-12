using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models;

namespace TwilioSdk.Requests.TwilioInsights;

/// <summary>
/// The inputs of the CreateQueryResults operation.
/// </summary>
public sealed record CreateQueryResultsRequest
{
    /// <summary>
    /// Number of items per page
    /// </summary>
    [Minimum(1)]
    public int? PageSize { get; init; }

    public required InsightsQueryRequest Body { get; init; }
}
