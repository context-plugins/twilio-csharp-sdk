using System.Text.Json.Serialization;

namespace Twilio.Models;

public record UpdateSenderIdCountryDefault
{
    /// <summary>
    /// Default Sender Id to use for replacement
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("default")]
    public bool? Default { get; init; }
}
