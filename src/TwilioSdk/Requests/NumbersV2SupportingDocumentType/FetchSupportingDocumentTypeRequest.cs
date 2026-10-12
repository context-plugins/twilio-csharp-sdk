namespace TwilioSdk.Requests.NumbersV2SupportingDocumentType;

/// <summary>
/// The inputs of the FetchSupportingDocumentType operation.
/// </summary>
public sealed record FetchSupportingDocumentTypeRequest
{
    /// <summary>
    /// The unique string that identifies the Supporting Document Type resource.
    /// </summary>
    public required string Sid { get; init; }
}
