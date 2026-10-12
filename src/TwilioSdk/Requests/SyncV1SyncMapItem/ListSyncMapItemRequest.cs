using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.SyncV1SyncMapItem;

/// <summary>
/// The inputs of the ListSyncMapItem operation.
/// </summary>
public sealed record ListSyncMapItemRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Map Item resources to read.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync Map with the Sync Map Item resource to fetch. Can be the Sync Map resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string MapSid { get; init; }

    /// <summary>
    /// How to order the Map Items returned by their <c>key</c> value. Can be: <c>asc</c> (ascending) or <c>desc</c> (descending) and the default is ascending. Map Items are <see href="https://en.wikipedia.org/wiki/Lexicographical_order">ordered lexicographically</see> by Item key.
    /// </summary>
    public ChallengeEnumListOrders? Order { get; init; }

    /// <summary>
    /// The <c>key</c> of the first Sync Map Item resource to read. See also <c>bounds</c>.
    /// </summary>
    public string? From { get; init; }

    /// <summary>
    /// Whether to include the Map Item referenced by the <c>from</c> parameter. Can be: <c>inclusive</c> to include the Map Item referenced by the <c>from</c> parameter or <c>exclusive</c> to start with the next Map Item. The default value is <c>inclusive</c>.
    /// </summary>
    public SyncMapItemEnumQueryFromBoundType? Bounds { get; init; }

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
