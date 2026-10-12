using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TrusthubV1SupportingDocumentApi;

/// <summary>
/// The inputs of the FetchSupportingDocument2 operation.
/// </summary>
public sealed record FetchSupportingDocument2Request
{
    /// <summary>
    /// The unique string created by Twilio to identify the Supporting Document resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RD[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
