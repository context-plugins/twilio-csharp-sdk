namespace TwilioSdk.Requests.SyncV1SyncList;

/// <summary>
/// The inputs of the UpdateSyncList operation.
/// </summary>
public sealed record UpdateSyncListRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Sync List resource to update.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync List resource to update. Can be the Sync List resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// An alias for <c>collection_ttl</c>. If both are provided, this value is ignored.
    /// </summary>
    public int? Ttl { get; init; }

    /// <summary>
    /// How long, <see href="https://www.twilio.com/docs/sync/limits#sync-payload-limits">in seconds</see>, before the Sync List expires (time-to-live) and is deleted.
    /// </summary>
    public int? CollectionTtl { get; init; }
}
