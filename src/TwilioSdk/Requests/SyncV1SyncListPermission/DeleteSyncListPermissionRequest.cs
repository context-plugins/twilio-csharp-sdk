namespace TwilioSdk.Requests.SyncV1SyncListPermission;

/// <summary>
/// The inputs of the DeleteSyncListPermission operation.
/// </summary>
public sealed record DeleteSyncListPermissionRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Sync List Permission resource to delete.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync List with the Sync List Permission resource to delete. Can be the Sync List resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string ListSid { get; init; }

    /// <summary>
    /// The application-defined string that uniquely identifies the User's Sync List Permission resource to delete.
    /// </summary>
    public required string Identity { get; init; }
}
