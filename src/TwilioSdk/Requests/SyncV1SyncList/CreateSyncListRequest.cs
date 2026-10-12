namespace TwilioSdk.Requests.SyncV1SyncList;

/// <summary>
/// The inputs of the CreateSyncList operation.
/// </summary>
public sealed record CreateSyncListRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> to create the new Sync List in.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// An application-defined string that uniquely identifies the resource. This value must be unique within its Service and it can be up to 320 characters long. The <c>unique_name</c> value can be used as an alternative to the <c>sid</c> in the URL path to address the resource.
    /// </summary>
    public string? UniqueName { get; init; }

    /// <summary>
    /// Alias for collection_ttl. If both are provided, this value is ignored.
    /// </summary>
    public int? Ttl { get; init; }

    /// <summary>
    /// How long, <see href="https://www.twilio.com/docs/sync/limits#sync-payload-limits">in seconds</see>, before the Sync List expires (time-to-live) and is deleted.
    /// </summary>
    public int? CollectionTtl { get; init; }
}
