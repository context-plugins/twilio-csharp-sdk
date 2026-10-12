namespace TwilioSdk.Requests.InsightsV1GetAccountReport;

/// <summary>
/// The inputs of the FetchAccountReport operation.
/// </summary>
public sealed record FetchAccountReportRequest
{
    /// <summary>
    /// A unique request id.
    /// </summary>
    public required string ReportId { get; init; }
}
