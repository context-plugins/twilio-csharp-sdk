using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.TrusthubV1TrustProducts;

/// <summary>
/// The inputs of the UpdateTrustProduct operation.
/// </summary>
public sealed record UpdateTrustProductRequest
{
    /// <summary>
    /// The unique string that we created to identify the Trust Product resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The verification status of the Trust Product resource.
    /// </summary>
    public TrustProductEnumStatus? Status { get; init; }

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
    /// The email address that will receive updates when the Trust Product resource changes status.
    /// </summary>
    public string? Email { get; init; }
}
