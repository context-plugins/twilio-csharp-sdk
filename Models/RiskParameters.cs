using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record RiskParameters
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("partner_sub_id")]
    [MaxLength(64)]
    public string? PartnerSubId { get; init; }
}
