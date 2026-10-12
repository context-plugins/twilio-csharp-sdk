namespace TwilioSdk.Requests.SyncV1SyncList;

/// <summary>
/// The inputs of the DeleteSyncList operation.
/// </summary>
public sealed record DeleteSyncListRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Sync List resource to delete.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync List resource to delete. Can be the Sync List resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string Sid { get; init; }
}
