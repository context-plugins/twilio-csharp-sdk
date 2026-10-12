namespace TwilioSdk.Requests.SyncV1SyncMapItem;

/// <summary>
/// The inputs of the FetchSyncMapItem operation.
/// </summary>
public sealed record FetchSyncMapItemRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Sync Map Item resource to fetch.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync Map with the Sync Map Item resource to fetch. Can be the Sync Map resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string MapSid { get; init; }

    /// <summary>
    /// The <c>key</c> value of the Sync Map Item resource to fetch.
    /// </summary>
    public required string Key { get; init; }
}
