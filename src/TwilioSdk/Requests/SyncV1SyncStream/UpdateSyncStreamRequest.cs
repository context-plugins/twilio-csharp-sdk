namespace TwilioSdk.Requests.SyncV1SyncStream;

/// <summary>
/// The inputs of the UpdateSyncStream operation.
/// </summary>
public sealed record UpdateSyncStreamRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Sync Stream resource to update.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Stream resource to update.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// How long, <see href="https://www.twilio.com/docs/sync/limits#sync-payload-limits">in seconds</see>, before the Stream expires and is deleted (time-to-live).
    /// </summary>
    public int? Ttl { get; init; }
}
