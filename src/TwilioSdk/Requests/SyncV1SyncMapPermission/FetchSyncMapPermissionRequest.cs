namespace TwilioSdk.Requests.SyncV1SyncMapPermission;

/// <summary>
/// The inputs of the FetchSyncMapPermission operation.
/// </summary>
public sealed record FetchSyncMapPermissionRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Sync Map Permission resource to fetch. Can be the Service's <c>sid</c> value or <c>default</c>.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync Map with the Sync Map Permission resource to fetch. Can be the Sync Map resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string MapSid { get; init; }

    /// <summary>
    /// The application-defined string that uniquely identifies the User's Sync Map Permission resource to fetch.
    /// </summary>
    public required string Identity { get; init; }
}
