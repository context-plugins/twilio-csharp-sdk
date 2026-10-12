using TwilioSdk.Models;

namespace TwilioSdk.Requests.InsightsV1CreateOutboundPhoneNumbersReport;

/// <summary>
/// The inputs of the CreateOutboundPhoneNumbersReport operation.
/// </summary>
public sealed record CreateOutboundPhoneNumbersReportRequest
{
    public InsightsV2CreatePhoneNumbersReportRequest? Body { get; init; }
}
