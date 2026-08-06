using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

public record ListTaskReservationResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reservations")]
    public IReadOnlyList<TaskrouterV1WorkspaceTaskTaskReservation>? Reservations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
