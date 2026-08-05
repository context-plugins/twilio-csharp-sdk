using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListOutboundPhoneNumbersReports
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reports")]
    public IReadOnlyList<InsightsV2OutboundPhoneNumberReport>? Reports { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
