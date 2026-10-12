namespace TwilioSdk.Requests.SyncV1SyncMapItem;

/// <summary>
/// The inputs of the CreateSyncMapItem operation.
/// </summary>
public sealed record CreateSyncMapItemRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> to create the Map Item in.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync Map to add the new Map Item to. Can be the Sync Map resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string MapSid { get; init; }

    /// <summary>
    /// The unique, user-defined key for the Map Item. Can be up to 320 characters long.
    /// </summary>
    public required string Key { get; init; }

    /// <summary>
    /// A JSON string that represents an arbitrary, schema-less object that the Map Item stores. Can be up to 16 KiB in length.
    /// </summary>
    public required object Data { get; init; }

    /// <summary>
    /// An alias for <c>item_ttl</c>. If both parameters are provided, this value is ignored.
    /// </summary>
    public int? Ttl { get; init; }

    /// <summary>
    /// How long, <see href="https://www.twilio.com/docs/sync/limits#sync-payload-limits">in seconds</see>, before the Map Item expires (time-to-live) and is deleted.
    /// </summary>
    public int? ItemTtl { get; init; }

    /// <summary>
    /// How long, <see href="https://www.twilio.com/docs/sync/limits#sync-payload-limits">in seconds</see>, before the Map Item's parent Sync Map expires (time-to-live) and is deleted.
    /// </summary>
    public int? CollectionTtl { get; init; }
}
