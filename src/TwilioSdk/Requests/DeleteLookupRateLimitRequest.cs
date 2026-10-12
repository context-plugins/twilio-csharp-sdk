namespace TwilioSdk.Requests;

/// <summary>
/// The inputs of the DeleteLookupRateLimit operation.
/// </summary>
public sealed record DeleteLookupRateLimitRequest
{
    /// <summary>
    /// bucket name
    /// </summary>
    public required string Field { get; init; }

    /// <summary>
    /// bucket name
    /// </summary>
    public required string Bucket { get; init; }
}
