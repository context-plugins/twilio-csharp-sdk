namespace TwilioSdk.Requests.SyncV1Document;

/// <summary>
/// The inputs of the UpdateDocument operation.
/// </summary>
public sealed record UpdateDocumentRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Document resource to update.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Document resource to update. Can be the Document resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// The If-Match HTTP request header
    /// </summary>
    public string? IfMatch { get; init; }

    /// <summary>
    /// A JSON string that represents an arbitrary, schema-less object that the Sync Document stores. Can be up to 16 KiB in length.
    /// </summary>
    public object? Data { get; init; }

    /// <summary>
    /// How long, <see href="https://www.twilio.com/docs/sync/limits#sync-payload-limits">in seconds</see>, before the Sync Document expires and is deleted (time-to-live).
    /// </summary>
    public int? Ttl { get; init; }
}
