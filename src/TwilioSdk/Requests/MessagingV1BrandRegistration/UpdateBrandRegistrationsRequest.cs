using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1BrandRegistration;

/// <summary>
/// The inputs of the UpdateBrandRegistrations operation.
/// </summary>
public sealed record UpdateBrandRegistrationsRequest
{
    /// <summary>
    /// The SID of the Brand Registration resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BN[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
