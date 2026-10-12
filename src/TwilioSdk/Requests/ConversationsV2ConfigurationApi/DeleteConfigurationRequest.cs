using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV2ConfigurationApi;

/// <summary>
/// The inputs of the DeleteConfiguration operation.
/// </summary>
public sealed record DeleteConfigurationRequest
{
    public required string Sid { get; init; }

    /// <summary>
    /// Client-generated UUID key to ensure idempotent behavior. Submitting the same key returns the original response without creating a duplicate operation. Keys are scoped to account + region with a 24-hour TTL.
    /// </summary>
    [RegularExpression("^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$")]
    public string? IdempotencyKey { get; init; }
}
