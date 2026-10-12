using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV2Regulation;

/// <summary>
/// The inputs of the FetchRegulation operation.
/// </summary>
public sealed record FetchRegulationRequest
{
    /// <summary>
    /// The unique string that identifies the Regulation resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RN[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// A boolean parameter indicating whether to include constraints or not for supporting end user, documents and their fields
    /// </summary>
    public bool? IncludeConstraints { get; init; }
}
