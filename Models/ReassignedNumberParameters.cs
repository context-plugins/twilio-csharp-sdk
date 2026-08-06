using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

public record ReassignedNumberParameters
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_verified_date")]
    [MaxLength(8)]
    public string? LastVerifiedDate { get; init; }
}
