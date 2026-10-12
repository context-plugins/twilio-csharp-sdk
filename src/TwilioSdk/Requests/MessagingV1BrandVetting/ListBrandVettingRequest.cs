using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.MessagingV1BrandVetting;

/// <summary>
/// The inputs of the ListBrandVetting operation.
/// </summary>
public sealed record ListBrandVettingRequest
{
    /// <summary>
    /// The SID of the Brand Registration resource of the vettings to read .
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BN[0-9a-fA-F]{32}$")]
    public required string BrandSid { get; init; }

    /// <summary>
    /// The third-party provider of the vettings to read
    /// </summary>
    public BrandVettingEnumVettingProvider? VettingProvider { get; init; }
}
