using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Balance;

/// <summary>
/// The inputs of the FetchBalance operation.
/// </summary>
public sealed record FetchBalanceRequest
{
    /// <summary>
    /// The unique SID identifier of the Account.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }
}
