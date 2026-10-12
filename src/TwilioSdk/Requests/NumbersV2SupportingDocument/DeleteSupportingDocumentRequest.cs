using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV2SupportingDocument;

/// <summary>
/// The inputs of the DeleteSupportingDocument operation.
/// </summary>
public sealed record DeleteSupportingDocumentRequest
{
    /// <summary>
    /// The unique string created by Twilio to identify the Supporting Document resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RD[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
