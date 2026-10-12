using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Contentv1ContentApi;

/// <summary>
/// The inputs of the DeleteContent operation.
/// </summary>
public sealed record DeleteContentRequest
{
    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Content resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^HX[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
