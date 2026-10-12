using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.NumbersV2Bundle;

/// <summary>
/// The inputs of the CreateBundle operation.
/// </summary>
public sealed record CreateBundleRequest
{
    /// <summary>
    /// The string that you assigned to describe the resource.
    /// </summary>
    public required string FriendlyName { get; init; }

    /// <summary>
    /// The email address that will receive updates when the Bundle resource changes status.
    /// </summary>
    public required string Email { get; init; }

    /// <summary>
    /// The URL we call to inform your application of status changes.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? StatusCallback { get; init; }

    /// <summary>
    /// The unique string of a regulation that is associated to the Bundle resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RN[0-9a-fA-F]{32}$")]
    public string? RegulationSid { get; init; }

    /// <summary>
    /// The <see href="https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2">ISO country code</see> of the Bundle's phone number country ownership request.
    /// </summary>
    public string? IsoCountry { get; init; }

    public BundleEnumEndUserType? EndUserType { get; init; }

    /// <summary>
    /// The type of phone number of the Bundle's ownership request. Can be <c>local</c>, <c>mobile</c>, <c>national</c>, or <c>toll-free</c>.
    /// </summary>
    public string? NumberType { get; init; }

    /// <summary>
    /// Indicates that Bundle is a Test Bundle and will be Auto-Rejected
    /// </summary>
    public bool? IsTest { get; init; }
}
