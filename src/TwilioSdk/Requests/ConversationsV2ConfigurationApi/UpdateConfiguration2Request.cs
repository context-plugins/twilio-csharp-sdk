using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models;

namespace TwilioSdk.Requests.ConversationsV2ConfigurationApi;

/// <summary>
/// The inputs of the UpdateConfiguration2 operation.
/// </summary>
public sealed record UpdateConfiguration2Request
{
    public required string Sid { get; init; }

    /// <summary>
    /// Client-generated UUID key to ensure idempotent behavior. Submitting the same key returns the original response without creating a duplicate operation. Keys are scoped to account + region with a 24-hour TTL.
    /// </summary>
    [RegularExpression("^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$")]
    public string? IdempotencyKey { get; init; }

    /// <summary>
    /// The configuration to update
    /// </summary>
    public V2ControlPlaneConfigurationsRequest1? Body { get; init; }
}
