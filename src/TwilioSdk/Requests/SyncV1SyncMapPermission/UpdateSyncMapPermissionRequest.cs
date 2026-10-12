namespace TwilioSdk.Requests.SyncV1SyncMapPermission;

/// <summary>
/// The inputs of the UpdateSyncMapPermission operation.
/// </summary>
public sealed record UpdateSyncMapPermissionRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Sync Map Permission resource to update. Can be the Service's <c>sid</c> value or <c>default</c>.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync Map with the Sync Map Permission resource to update. Can be the Sync Map resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string MapSid { get; init; }

    /// <summary>
    /// The application-defined string that uniquely identifies the User's Sync Map Permission resource to update.
    /// </summary>
    public required string Identity { get; init; }

    /// <summary>
    /// Whether the identity can read the Sync Map and its Items. Default value is <c>false</c>.
    /// </summary>
    public required bool Read { get; init; }

    /// <summary>
    /// Whether the identity can create, update, and delete Items in the Sync Map. Default value is <c>false</c>.
    /// </summary>
    public required bool Write { get; init; }

    /// <summary>
    /// Whether the identity can delete the Sync Map. Default value is <c>false</c>.
    /// </summary>
    public required bool Manage { get; init; }
}
