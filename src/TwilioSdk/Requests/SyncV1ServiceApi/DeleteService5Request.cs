namespace TwilioSdk.Requests.SyncV1ServiceApi;

/// <summary>
/// The inputs of the DeleteService5 operation.
/// </summary>
public sealed record DeleteService5Request
{
    /// <summary>
    /// The SID of the Service resource to delete.
    /// </summary>
    public required string Sid { get; init; }
}
