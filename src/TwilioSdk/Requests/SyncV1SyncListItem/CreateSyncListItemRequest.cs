namespace TwilioSdk.Requests.SyncV1SyncListItem;

/// <summary>
/// The inputs of the CreateSyncListItem operation.
/// </summary>
public sealed record CreateSyncListItemRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> to create the new List Item in.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync List to add the new List Item to. Can be the Sync List resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string ListSid { get; init; }

    /// <summary>
    /// A JSON string that represents an arbitrary, schema-less object that the List Item stores. Can be up to 16 KiB in length.
    /// </summary>
    public required object Data { get; init; }

    /// <summary>
    /// An alias for <c>item_ttl</c>. If both parameters are provided, this value is ignored.
    /// </summary>
    public int? Ttl { get; init; }

    /// <summary>
    /// How long, <see href="https://www.twilio.com/docs/sync/limits#sync-payload-limits">in seconds</see>, before the List Item expires (time-to-live) and is deleted.
    /// </summary>
    public int? ItemTtl { get; init; }

    /// <summary>
    /// How long, <see href="https://www.twilio.com/docs/sync/limits#sync-payload-limits">in seconds</see>, before the List Item's parent Sync List expires (time-to-live) and is deleted.
    /// </summary>
    public int? CollectionTtl { get; init; }
}
