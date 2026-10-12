using TwilioSdk.Models;

namespace TwilioSdk.Requests;

/// <summary>
/// The inputs of the UpdateLookupRateLimit operation.
/// </summary>
public sealed record UpdateLookupRateLimitRequest
{
    /// <summary>
    /// field name
    /// </summary>
    public required string Field { get; init; }

    /// <summary>
    /// bucket name
    /// </summary>
    public required string Bucket { get; init; }

    public RateLimitRequest? Body { get; init; }
}
