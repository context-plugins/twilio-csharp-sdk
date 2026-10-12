namespace TwilioSdk.Requests.SyncV1SyncMap;

/// <summary>
/// The inputs of the UpdateSyncMap operation.
/// </summary>
public sealed record UpdateSyncMapRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Sync Map resource to update.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync Map resource to update. Can be the Sync Map's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// An alias for <c>collection_ttl</c>. If both parameters are provided, this value is ignored.
    /// </summary>
    public int? Ttl { get; init; }

    /// <summary>
    /// How long, <see href="https://www.twilio.com/docs/sync/limits#sync-payload-limits">in seconds</see>, before the Sync Map expires (time-to-live) and is deleted.
    /// </summary>
    public int? CollectionTtl { get; init; }
}
