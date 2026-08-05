using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListInteractionChannelInviteResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invites")]
    public IReadOnlyList<FlexV1InteractionInteractionChannelInteractionChannelInvite>? Invites { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
