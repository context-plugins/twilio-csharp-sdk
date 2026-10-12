namespace TwilioSdk.Requests.SyncV1DocumentPermission;

/// <summary>
/// The inputs of the UpdateDocumentPermission operation.
/// </summary>
public sealed record UpdateDocumentPermissionRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Document Permission resource to update.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync Document with the Document Permission resource to update. Can be the Document resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string DocumentSid { get; init; }

    /// <summary>
    /// The application-defined string that uniquely identifies the User's Document Permission resource to update.
    /// </summary>
    public required string Identity { get; init; }

    /// <summary>
    /// Whether the identity can read the Sync Document. Default value is <c>false</c>.
    /// </summary>
    public required bool Read { get; init; }

    /// <summary>
    /// Whether the identity can update the Sync Document. Default value is <c>false</c>.
    /// </summary>
    public required bool Write { get; init; }

    /// <summary>
    /// Whether the identity can delete the Sync Document. Default value is <c>false</c>.
    /// </summary>
    public required bool Manage { get; init; }
}
