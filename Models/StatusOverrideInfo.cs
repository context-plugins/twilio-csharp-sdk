using System.Text.Json.Serialization;
using Twilio.Models.Enums;

namespace Twilio.Models;

/// <summary>
/// The override status of the country for the sender Id
/// </summary>
public record StatusOverrideInfo
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public Status11? Status { get; init; }
}
