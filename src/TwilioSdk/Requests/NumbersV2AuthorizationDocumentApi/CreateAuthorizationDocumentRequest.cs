using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV2AuthorizationDocumentApi;

/// <summary>
/// The inputs of the CreateAuthorizationDocument operation.
/// </summary>
public sealed record CreateAuthorizationDocumentRequest
{
    /// <summary>
    /// A 34 character string that uniquely identifies the Address resource that is associated with this AuthorizationDocument.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AD[0-9a-fA-F]{32}$")]
    public required string AddressSid { get; init; }

    /// <summary>
    /// Email that this AuthorizationDocument will be sent to for signing.
    /// </summary>
    public required string Email { get; init; }

    /// <summary>
    /// The contact phone number of the person authorized to sign the Authorization Document.
    /// </summary>
    public required string ContactPhoneNumber { get; init; }

    /// <summary>
    /// A list of HostedNumberOrder sids that this AuthorizationDocument will authorize for hosting phone number capabilities on Twilio's platform.
    /// </summary>
    public required IReadOnlyList<string> HostedNumberOrderSids { get; init; }

    /// <summary>
    /// The title of the person authorized to sign the Authorization Document for this phone number.
    /// </summary>
    public string? ContactTitle { get; init; }

    /// <summary>
    /// Email recipients who will be informed when an Authorization Document has been sent and signed.
    /// </summary>
    public IReadOnlyList<string>? CcEmails { get; init; }
}
