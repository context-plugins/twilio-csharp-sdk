namespace TwilioSdk.Requests.TrusthubV1SupportingDocumentType;

/// <summary>
/// The inputs of the FetchSupportingDocumentType2 operation.
/// </summary>
public sealed record FetchSupportingDocumentType2Request
{
    /// <summary>
    /// The unique string that identifies the Supporting Document Type resource.
    /// </summary>
    public required string Sid { get; init; }
}
