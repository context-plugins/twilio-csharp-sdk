using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.InsightsV1GetOutboundPhoneNumbersReport;

/// <summary>
/// The inputs of the ListOutboundPhoneNumbersReport operation.
/// </summary>
public sealed record ListOutboundPhoneNumbersReportRequest
{
    /// <summary>
    /// A unique Report Id.
    /// </summary>
    public required string ReportId { get; init; }

    /// <summary>
    /// How many resources to return in each list page.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public long? PageSize { get; init; }

    /// <summary>
    /// The page index. This value is simply for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token. This is provided by the API.
    /// </summary>
    public string? PageToken { get; init; }
}
