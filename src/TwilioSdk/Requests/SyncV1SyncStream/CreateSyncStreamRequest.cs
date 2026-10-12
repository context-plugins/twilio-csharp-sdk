namespace TwilioSdk.Requests.SyncV1SyncStream;

/// <summary>
/// The inputs of the CreateSyncStream operation.
/// </summary>
public sealed record CreateSyncStreamRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> to create the new Stream in.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// An application-defined string that uniquely identifies the resource. This value must be unique within its Service and it can be up to 320 characters long. The <c>unique_name</c> value can be used as an alternative to the <c>sid</c> in the URL path to address the resource.
    /// </summary>
    public string? UniqueName { get; init; }

    /// <summary>
    /// How long, <see href="https://www.twilio.com/docs/sync/limits#sync-payload-limits">in seconds</see>, before the Stream expires and is deleted (time-to-live).
    /// </summary>
    public int? Ttl { get; init; }
}
