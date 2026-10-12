namespace TwilioSdk.Requests.SyncV1SyncListItem;

/// <summary>
/// The inputs of the FetchSyncListItem operation.
/// </summary>
public sealed record FetchSyncListItemRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Sync List Item resource to fetch.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync List with the Sync List Item resource to fetch. Can be the Sync List resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string ListSid { get; init; }

    /// <summary>
    /// The index of the Sync List Item resource to fetch.
    /// </summary>
    public required int Index { get; init; }
}
