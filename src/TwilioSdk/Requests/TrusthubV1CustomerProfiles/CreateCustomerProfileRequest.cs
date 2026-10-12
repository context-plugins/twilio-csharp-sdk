using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.TrusthubV1CustomerProfiles;

/// <summary>
/// The inputs of the CreateCustomerProfile operation.
/// </summary>
public sealed record CreateCustomerProfileRequest
{
    /// <summary>
    /// The string that you assigned to describe the resource.
    /// </summary>
    public required string FriendlyName { get; init; }

    /// <summary>
    /// The email address that will receive updates when the Customer-Profile resource changes status.
    /// </summary>
    public required string Email { get; init; }

    /// <summary>
    /// The unique string of a policy that is associated to the Customer-Profile resource.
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
