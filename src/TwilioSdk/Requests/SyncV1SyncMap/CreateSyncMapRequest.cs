namespace TwilioSdk.Requests.SyncV1SyncMap;

/// <summary>
/// The inputs of the CreateSyncMap operation.
/// </summary>
public sealed record CreateSyncMapRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> to create the Sync Map in.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// An application-defined string that uniquely identifies the resource. It can be used as an alternative to the <c>sid</c> in the URL path to address the resource.
    /// </summary>
    public string? UniqueName { get; init; }

    /// <summary>
    /// An alias for <c>collection_ttl</c>. If both parameters are provided, this value is ignored.
    /// </summary>
    public int? Ttl { get; init; }

    /// <summary>
    /// How long, <see href="https://www.twilio.com/docs/sync/limits#sync-payload-limits">in seconds</see>, before the Sync Map expires (time-to-live) and is deleted.
    /// </summary>
    public int? CollectionTtl { get; init; }
}
