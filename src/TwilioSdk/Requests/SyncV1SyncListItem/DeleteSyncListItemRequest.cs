namespace TwilioSdk.Requests.SyncV1SyncListItem;

/// <summary>
/// The inputs of the DeleteSyncListItem operation.
/// </summary>
public sealed record DeleteSyncListItemRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Sync List Item resource to delete.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync List with the Sync List Item resource to delete. Can be the Sync List resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string ListSid { get; init; }

    /// <summary>
    /// The index of the Sync List Item resource to delete.
    /// </summary>
    public required int Index { get; init; }

    /// <summary>
    /// If provided, applies this mutation if (and only if) the “revision” field of this [map item] matches the provided value. This matches the semantics of (and is implemented with) the HTTP <see href="https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/If-Match">If-Match header</see>.
    /// </summary>
    public string? IfMatch { get; init; }
}
