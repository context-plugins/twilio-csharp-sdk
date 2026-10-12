namespace TwilioSdk.Requests;

/// <summary>
/// The inputs of the FetchLookupRateLimit operation.
/// </summary>
public sealed record FetchLookupRateLimitRequest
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
