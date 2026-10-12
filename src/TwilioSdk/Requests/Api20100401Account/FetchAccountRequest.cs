using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Account;

/// <summary>
/// The inputs of the FetchAccount operation.
/// </summary>
public sealed record FetchAccountRequest
{
    /// <summary>
    /// The Account Sid that uniquely identifies the account to fetch
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
