using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

public record StudioV2FlowValidate
{
    /// <summary>
    /// Boolean if the flow definition is valid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("valid")]
    public bool? Valid { get; init; }
}
