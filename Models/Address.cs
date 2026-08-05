using System.Text.Json.Serialization;
using Twilio.Models.Enums;

namespace Twilio.Models;

public record Address
{
    [JsonPropertyName("channel")]
    public required Channel5 Channel { get; init; }

    [JsonPropertyName("address")]
    public required string AddressValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("channelId")]
    public string? ChannelId { get; init; }
}
