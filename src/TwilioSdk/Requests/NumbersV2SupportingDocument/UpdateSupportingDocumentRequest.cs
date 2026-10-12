using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV2SupportingDocument;

/// <summary>
/// The inputs of the UpdateSupportingDocument operation.
/// </summary>
public sealed record UpdateSupportingDocumentRequest
{
    /// <summary>
    /// The unique string created by Twilio to identify the Supporting Document resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RD[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The string that you assigned to describe the resource.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The set of parameters that are the attributes of the Supporting Document resource which are derived Supporting Document Types.
    /// </summary>
    public object? Attributes { get; init; }
}
