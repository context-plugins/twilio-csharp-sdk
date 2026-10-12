namespace TwilioSdk.Requests.SyncV1Document;

/// <summary>
/// The inputs of the CreateDocument operation.
/// </summary>
public sealed record CreateDocumentRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> to create the new Document resource in.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// An application-defined string that uniquely identifies the Sync Document
    /// </summary>
    public string? UniqueName { get; init; }

    /// <summary>
    /// A JSON string that represents an arbitrary, schema-less object that the Sync Document stores. Can be up to 16 KiB in length.
    /// </summary>
    public object? Data { get; init; }

    /// <summary>
    /// How long, <see href="https://www.twilio.com/docs/sync/limits#sync-payload-limits">in seconds</see>, before the Sync Document expires and is deleted (the Sync Document's time-to-live).
    /// </summary>
    public int? Ttl { get; init; }
}
