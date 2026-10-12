using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV2Bundle;

/// <summary>
/// The inputs of the DeleteBundle operation.
/// </summary>
public sealed record DeleteBundleRequest
{
    /// <summary>
    /// The unique string that we created to identify the Bundle resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
