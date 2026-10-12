namespace TwilioSdk.Requests.TrusthubV1SupportingDocumentApi;

/// <summary>
/// The inputs of the CreateSupportingDocument2 operation.
/// </summary>
public sealed record CreateSupportingDocument2Request
{
    /// <summary>
    /// The string that you assigned to describe the resource.
    /// </summary>
    public required string FriendlyName { get; init; }

    /// <summary>
    /// The type of the Supporting Document.
    /// </summary>
    public required string Type { get; init; }

    /// <summary>
    /// The set of parameters that are the attributes of the Supporting Documents resource which are derived Supporting Document Types.
    /// </summary>
    public object? Attributes { get; init; }
}
