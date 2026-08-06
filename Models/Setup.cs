using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

public record Setup
{
    [JsonPropertyName("charges_apply")]
    public required bool ChargesApply { get; init; }
}
