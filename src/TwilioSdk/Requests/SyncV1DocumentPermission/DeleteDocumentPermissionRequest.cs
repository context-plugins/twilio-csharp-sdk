namespace TwilioSdk.Requests.SyncV1DocumentPermission;

/// <summary>
/// The inputs of the DeleteDocumentPermission operation.
/// </summary>
public sealed record DeleteDocumentPermissionRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Document Permission resource to delete.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync Document with the Document Permission resource to delete. Can be the Document resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string DocumentSid { get; init; }

    /// <summary>
    /// The application-defined string that uniquely identifies the User's Document Permission resource to delete.
    /// </summary>
    public required string Identity { get; init; }
}
