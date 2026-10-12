namespace TwilioSdk.Requests.SyncV1SyncMap;

/// <summary>
/// The inputs of the DeleteSyncMap operation.
/// </summary>
public sealed record DeleteSyncMapRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Sync Map resource to delete.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync Map resource to delete. Can be the Sync Map's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string Sid { get; init; }
}
