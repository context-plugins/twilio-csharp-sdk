using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.MessagingV1BrandVetting;

/// <summary>
/// The inputs of the CreateBrandVetting operation.
/// </summary>
public sealed record CreateBrandVettingRequest
{
    /// <summary>
    /// The SID of the Brand Registration resource of the vettings to create .
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BN[0-9a-fA-F]{32}$")]
    public required string BrandSid { get; init; }

    /// <summary>
    /// The third-party provider that has conducted the vetting. One of “CampaignVerify” (Campaign Verify tokens) or “AEGIS” (Secondary Vetting).
    /// </summary>
    public required BrandVettingEnumVettingProvider VettingProvider { get; init; }

    /// <summary>
    /// The unique ID of the vetting
    /// </summary>
    public string? VettingId { get; init; }
}
