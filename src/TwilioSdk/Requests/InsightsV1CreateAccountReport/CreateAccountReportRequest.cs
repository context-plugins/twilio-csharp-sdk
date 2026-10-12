using TwilioSdk.Models;

namespace TwilioSdk.Requests.InsightsV1CreateAccountReport;

/// <summary>
/// The inputs of the CreateAccountReport operation.
/// </summary>
public sealed record CreateAccountReportRequest
{
    public InsightsV2CreateAccountReportRequest? Body { get; init; }
}
