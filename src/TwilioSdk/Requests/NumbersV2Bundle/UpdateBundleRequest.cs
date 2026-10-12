using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.NumbersV2Bundle;

/// <summary>
/// The inputs of the UpdateBundle operation.
/// </summary>
public sealed record UpdateBundleRequest
{
    /// <summary>
    /// The unique string that we created to identify the Bundle resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The verification status of the Bundle resource.
    /// </summary>
    public BundleEnumStatus? Status { get; init; }

    /// <summary>
    /// The URL we call to inform your application of status changes.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? StatusCallback { get; init; }

    /// <summary>
    /// The string that you assigned to describe the resource.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The email address that will receive updates when the Bundle resource changes status.
    /// </summary>
    public string? Email { get; init; }
}
