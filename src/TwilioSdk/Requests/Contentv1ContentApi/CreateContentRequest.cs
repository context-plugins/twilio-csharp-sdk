using TwilioSdk.Models;

namespace TwilioSdk.Requests.Contentv1ContentApi;

/// <summary>
/// The inputs of the CreateContent operation.
/// </summary>
public sealed record CreateContentRequest
{
    public required ContentCreateRequest Body { get; init; }
}
