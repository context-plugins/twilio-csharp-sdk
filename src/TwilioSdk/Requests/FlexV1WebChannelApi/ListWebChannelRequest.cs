using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.FlexV1WebChannelApi;

/// <summary>
/// The inputs of the ListWebChannel operation.
/// </summary>
public sealed record ListWebChannelRequest
{
    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 1000.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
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
