namespace TwilioSdk.Requests.SyncV1SyncStream;

/// <summary>
/// The inputs of the FetchSyncStream operation.
/// </summary>
public sealed record FetchSyncStreamRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Sync Stream resource to fetch.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Stream resource to fetch.
    /// </summary>
    public required string Sid { get; init; }
}
