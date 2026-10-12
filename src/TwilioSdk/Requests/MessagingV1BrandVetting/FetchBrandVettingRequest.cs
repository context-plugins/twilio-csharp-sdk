using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1BrandVetting;

/// <summary>
/// The inputs of the FetchBrandVetting operation.
/// </summary>
public sealed record FetchBrandVettingRequest
{
    /// <summary>
    /// The SID of the Brand Registration resource of the vettings to read .
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BN[0-9a-fA-F]{32}$")]
    public required string BrandSid { get; init; }

    /// <summary>
    /// The Twilio SID of the third-party vetting record.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VT[0-9a-fA-F]{32}$")]
    public required string BrandVettingSid { get; init; }
}
