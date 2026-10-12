using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.TrusthubV1TrustProducts;

/// <summary>
/// The inputs of the CreateTrustProduct operation.
/// </summary>
public sealed record CreateTrustProductRequest
{
    /// <summary>
    /// The string that you assigned to describe the resource.
    /// </summary>
    public required string FriendlyName { get; init; }

    /// <summary>
    /// The email address that will receive updates when the Trust Product resource changes status.
    /// </summary>
    public required string Email { get; init; }

    /// <summary>
    /// The unique string of a policy that is associated to the Trust Product resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RN[0-9a-fA-F]{32}$")]
    public required string PolicySid { get; init; }

    /// <summary>
    /// The URL we call to inform your application of status changes.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? StatusCallback { get; init; }
}
