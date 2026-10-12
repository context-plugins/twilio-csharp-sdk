namespace TwilioSdk.Requests.ProxyV1ServiceApi;

/// <summary>
/// The inputs of the FetchService4 operation.
/// </summary>
public sealed record FetchService4Request
{
    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Service resource to fetch.
    /// </summary>
    public required string Sid { get; init; }
}
