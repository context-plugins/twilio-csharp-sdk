using System.Collections.Generic;
using System.Text.Json.Serialization;
using TwilioSdk.Models.AnyOf;

namespace TwilioSdk.Models;

public record ListUsAppToPersonResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compliance")]
    public IReadOnlyList<MessagingV1ServiceUsAppToPersonResponse>? Compliance { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
