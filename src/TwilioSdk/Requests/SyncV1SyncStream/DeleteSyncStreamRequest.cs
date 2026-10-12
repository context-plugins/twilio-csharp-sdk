namespace TwilioSdk.Requests.SyncV1SyncStream;

/// <summary>
/// The inputs of the DeleteSyncStream operation.
/// </summary>
public sealed record DeleteSyncStreamRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Sync Stream resource to delete.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Stream resource to delete.
    /// </summary>
    public required string Sid { get; init; }
}
