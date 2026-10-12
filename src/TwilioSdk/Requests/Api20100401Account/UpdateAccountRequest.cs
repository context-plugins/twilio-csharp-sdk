using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Account;

/// <summary>
/// The inputs of the UpdateAccount operation.
/// </summary>
public sealed record UpdateAccountRequest
{
    /// <summary>
    /// The Account Sid that uniquely identifies the account to update
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// Update the human-readable description of this Account
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The status of this account. Usually <c>active</c>, but can be <c>suspended</c> or <c>closed</c>.
    /// </summary>
    public AccountEnumStatus? Status { get; init; }
}
