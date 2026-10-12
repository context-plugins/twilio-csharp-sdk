namespace TwilioSdk.Requests.SyncV1SyncMapItem;

/// <summary>
/// The inputs of the DeleteSyncMapItem operation.
/// </summary>
public sealed record DeleteSyncMapItemRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Sync Map Item resource to delete.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync Map with the Sync Map Item resource to delete. Can be the Sync Map resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string MapSid { get; init; }

    /// <summary>
    /// The <c>key</c> value of the Sync Map Item resource to delete.
    /// </summary>
    public required string Key { get; init; }

    /// <summary>
    /// If provided, applies this mutation if (and only if) the “revision” field of this [map item] matches the provided value. This matches the semantics of (and is implemented with) the HTTP <see href="https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/If-Match">If-Match header</see>.
    /// </summary>
    public string? IfMatch { get; init; }
}
