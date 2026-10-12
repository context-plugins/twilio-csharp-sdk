using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models;

namespace TwilioSdk.Requests.Contentv1ContentApi;

/// <summary>
/// The inputs of the UpdateContent operation.
/// </summary>
public sealed record UpdateContentRequest
{
    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Content resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^HX[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    public required ContentUpdateRequest Body { get; init; }
}
