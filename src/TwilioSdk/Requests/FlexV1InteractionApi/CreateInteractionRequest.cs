using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1InteractionApi;

/// <summary>
/// The inputs of the CreateInteraction operation.
/// </summary>
public sealed record CreateInteractionRequest
{
    /// <summary>
    /// The Interaction's channel.
    /// </summary>
    public required object Channel { get; init; }

    /// <summary>
    /// The Interaction's routing logic.
    /// </summary>
    public object? Routing { get; init; }

    /// <summary>
    /// The Interaction context sid is used for adding a context lookup sid
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^HQ[0-9a-fA-F]{32}$")]
    public string? InteractionContextSid { get; init; }

    /// <summary>
    /// The unique identifier for Interaction level webhook
    /// </summary>
    public string? WebhookTtid { get; init; }
}
