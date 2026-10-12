namespace TwilioSdk.Requests.SyncV1ServiceApi;

/// <summary>
/// The inputs of the FetchService5 operation.
/// </summary>
public sealed record FetchService5Request
{
    /// <summary>
    /// The SID of the Service resource to fetch.
    /// </summary>
    public required string Sid { get; init; }
}
