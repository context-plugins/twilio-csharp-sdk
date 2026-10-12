using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1BrandRegistration;

/// <summary>
/// The inputs of the FetchBrandRegistrations operation.
/// </summary>
public sealed record FetchBrandRegistrationsRequest
{
    /// <summary>
    /// The SID of the Brand Registration resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BN[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
