using TwilioSdk.Models;

namespace TwilioSdk.Requests.InsightsV1CreateInboundPhoneNumbersReport;

/// <summary>
/// The inputs of the CreateInboundPhoneNumbersReport operation.
/// </summary>
public sealed record CreateInboundPhoneNumbersReportRequest
{
    public InsightsV2CreatePhoneNumbersReportRequest? Body { get; init; }
}
