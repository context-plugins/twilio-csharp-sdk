using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

public record V2ControlPlaneConfigurationsResponse
{
    [JsonPropertyName("configurations")]
    [MinLength(0)]
    public required IReadOnlyList<ConversationsV2Configuration> Configurations { get; init; }

    [JsonPropertyName("meta")]
    public required Meta1 Meta { get; init; }
}
