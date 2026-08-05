using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListChannelsSenderResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("senders")]
    public IReadOnlyList<MessagingV2ChannelsSenderResponse>? Senders { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
