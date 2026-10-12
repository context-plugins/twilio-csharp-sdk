namespace TwilioSdk.Requests.SyncV1SyncListPermission;

/// <summary>
/// The inputs of the UpdateSyncListPermission operation.
/// </summary>
public sealed record UpdateSyncListPermissionRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Sync List Permission resource to update.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync List with the Sync List Permission resource to update. Can be the Sync List resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string ListSid { get; init; }

    /// <summary>
    /// The application-defined string that uniquely identifies the User's Sync List Permission resource to update.
    /// </summary>
    public required string Identity { get; init; }

    /// <summary>
    /// Whether the identity can read the Sync List and its Items. Default value is <c>false</c>.
    /// </summary>
    public required bool Read { get; init; }

    /// <summary>
    /// Whether the identity can create, update, and delete Items in the Sync List. Default value is <c>false</c>.
    /// </summary>
    public required bool Write { get; init; }

    /// <summary>
    /// Whether the identity can delete the Sync List. Default value is <c>false</c>.
    /// </summary>
    public required bool Manage { get; init; }
}
