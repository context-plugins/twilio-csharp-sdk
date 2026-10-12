namespace TwilioSdk.Requests.TwilioInsights;

/// <summary>
/// The inputs of the FetchQueryResults operation.
/// </summary>
public sealed record FetchQueryResultsRequest
{
    /// <summary>
    /// Pagination token
    /// </summary>
    public required string PageToken { get; init; }
}
