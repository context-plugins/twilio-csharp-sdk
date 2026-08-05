using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListChannelSenderResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("senders")]
    public IReadOnlyList<MessagingV1ServiceChannelSender>? Senders { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
