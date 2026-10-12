namespace TwilioSdk.Requests.SyncV1SyncMapItem;

/// <summary>
/// The inputs of the UpdateSyncMapItem operation.
/// </summary>
public sealed record UpdateSyncMapItemRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Sync Map Item resource to update.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync Map with the Sync Map Item resource to update. Can be the Sync Map resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string MapSid { get; init; }

    /// <summary>
    /// The <c>key</c> value of the Sync Map Item resource to update.
    /// </summary>
    public required string Key { get; init; }

    /// <summary>
    /// If provided, applies this mutation if (and only if) the “revision” field of this [map item] matches the provided value. This matches the semantics of (and is implemented with) the HTTP <see href="https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/If-Match">If-Match header</see>.
    /// </summary>
    public string? IfMatch { get; init; }

    /// <summary>
    /// A JSON string that represents an arbitrary, schema-less object that the Map Item stores. Can be up to 16 KiB in length.
    /// </summary>
    public object? Data { get; init; }

    /// <summary>
    /// An alias for <c>item_ttl</c>. If both parameters are provided, this value is ignored.
    /// </summary>
    public int? Ttl { get; init; }

    /// <summary>
    /// How long, <see href="https://www.twilio.com/docs/sync/limits#sync-payload-limits">in seconds</see>, before the Map Item expires (time-to-live) and is deleted.
    /// </summary>
    public int? ItemTtl { get; init; }

    /// <summary>
    /// How long, <see href="https://www.twilio.com/docs/sync/limits#sync-payload-limits">in seconds</see>, before the Map Item's parent Sync Map expires (time-to-live) and is deleted. This parameter can only be used when the Map Item's <c>data</c> or <c>ttl</c> is updated in the same request.
    /// </summary>
    public int? CollectionTtl { get; init; }
}
