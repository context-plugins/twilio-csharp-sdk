using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1ServiceApi;

/// <summary>
/// The inputs of the DeleteService3 operation.
/// </summary>
public sealed record DeleteService3Request
{
    /// <summary>
    /// A 34 character string that uniquely identifies this resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
