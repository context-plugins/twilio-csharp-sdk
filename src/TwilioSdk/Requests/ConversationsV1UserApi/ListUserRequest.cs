using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.ConversationsV1UserApi;

/// <summary>
/// The inputs of the ListUser operation.
/// </summary>
public sealed record ListUserRequest
{
    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 50.
    /// </summary>
    [Minimum(1)]
    [Maximum(50)]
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
