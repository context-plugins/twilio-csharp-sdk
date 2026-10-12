using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV2BundleCopy;

/// <summary>
/// The inputs of the CreateBundleCopy operation.
/// </summary>
public sealed record CreateBundleCopyRequest
{
    /// <summary>
    /// The unique string that identifies the Bundle to be copied.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string BundleSid { get; init; }

    /// <summary>
    /// The string that you assigned to describe the copied bundle.
    /// </summary>
    public string? FriendlyName { get; init; }
}
