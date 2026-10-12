using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1CredentialApi;

/// <summary>
/// The inputs of the DeleteCredential operation.
/// </summary>
public sealed record DeleteCredentialRequest
{
    /// <summary>
    /// A 34 character string that uniquely identifies this resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CR[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
