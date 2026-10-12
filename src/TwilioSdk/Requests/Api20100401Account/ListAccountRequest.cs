using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Account;

/// <summary>
/// The inputs of the ListAccount operation.
/// </summary>
public sealed record ListAccountRequest
{
    /// <summary>
    /// Only return the Account resources with friendly names that exactly match this name.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// Only return Account resources with the given status. Can be <c>closed</c>, <c>suspended</c> or <c>active</c>.
    /// </summary>
    public AccountEnumStatus? Status { get; init; }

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
