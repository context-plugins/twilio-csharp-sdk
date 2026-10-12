using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV2AuthorizationDocumentApi;

/// <summary>
/// The inputs of the FetchAuthorizationDocument operation.
/// </summary>
public sealed record FetchAuthorizationDocumentRequest
{
    /// <summary>
    /// A 34 character string that uniquely identifies this AuthorizationDocument.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^PX[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
