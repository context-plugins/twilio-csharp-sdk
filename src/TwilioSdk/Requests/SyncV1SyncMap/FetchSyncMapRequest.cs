namespace TwilioSdk.Requests.SyncV1SyncMap;

/// <summary>
/// The inputs of the FetchSyncMap operation.
/// </summary>
public sealed record FetchSyncMapRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Sync Map resource to fetch.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync Map resource to fetch. Can be the Sync Map's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string Sid { get; init; }
}
