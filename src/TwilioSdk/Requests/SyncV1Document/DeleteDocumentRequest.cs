namespace TwilioSdk.Requests.SyncV1Document;

/// <summary>
/// The inputs of the DeleteDocument operation.
/// </summary>
public sealed record DeleteDocumentRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Document resource to delete.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Document resource to delete. Can be the Document resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string Sid { get; init; }
}
