using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1BrandRegistrationOtp;

/// <summary>
/// The inputs of the CreateBrandRegistrationOtp operation.
/// </summary>
public sealed record CreateBrandRegistrationOtpRequest
{
    /// <summary>
    /// Brand Registration Sid of Sole Proprietor Brand.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BN[0-9a-fA-F]{32}$")]
    public required string BrandRegistrationSid { get; init; }
}
