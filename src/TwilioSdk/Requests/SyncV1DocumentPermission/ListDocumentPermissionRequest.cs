using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.SyncV1DocumentPermission;

/// <summary>
/// The inputs of the ListDocumentPermission operation.
/// </summary>
public sealed record ListDocumentPermissionRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> with the Document Permission resources to read.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync Document with the Document Permission resources to read. Can be the Document resource's <c>sid</c> or its <c>unique_name</c>.
    /// </summary>
    public required string DocumentSid { get; init; }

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
