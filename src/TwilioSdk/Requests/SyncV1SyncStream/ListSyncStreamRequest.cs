using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.SyncV1SyncStream;

/// <summary>
/// The inputs of the ListSyncStream operation.
/// </summary>
public sealed record ListSyncStreamRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Stream resources to read.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 100.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public long? PageSize { get; init; }

    /// <summary>
    /// The page index. This value is simply for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token. This is provided by the API.
    /// </summary>
    public string? PageToken { get; init; }
}
