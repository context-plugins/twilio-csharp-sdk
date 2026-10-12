using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1InteractionApi;

/// <summary>
/// The inputs of the UpdateInteraction operation.
/// </summary>
public sealed record UpdateInteractionRequest
{
    /// <summary>
    /// The SID of the Interaction resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KD[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The unique identifier for Interaction level webhook
    /// </summary>
    public string? WebhookTtid { get; init; }
}
