using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV1PortingPortabilityApi;

/// <summary>
/// The inputs of the FetchPortingPortability operation.
/// </summary>
public sealed record FetchPortingPortabilityRequest
{
    /// <summary>
    /// Phone number to check portability in e164 format.
    /// </summary>
    public required string PhoneNumber { get; init; }

    /// <summary>
    /// Account Sid to which the number will be ported. This can be used to determine if a sub account already has the number in its inventory or a different sub account. If this is not provided, the authenticated account will be assumed to be the target account.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public string? TargetAccountSid { get; init; }

    /// <summary>
    /// Address Sid of customer to which the number will be ported.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AD[0-9a-fA-F]{32}$")]
    public string? AddressSid { get; init; }
}
