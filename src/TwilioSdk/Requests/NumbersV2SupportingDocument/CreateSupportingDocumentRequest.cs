namespace TwilioSdk.Requests.NumbersV2SupportingDocument;

/// <summary>
/// The inputs of the CreateSupportingDocument operation.
/// </summary>
public sealed record CreateSupportingDocumentRequest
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
