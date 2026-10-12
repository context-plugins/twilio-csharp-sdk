using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV2ReplaceItems;

/// <summary>
/// The inputs of the CreateReplaceItems operation.
/// </summary>
public sealed record CreateReplaceItemsRequest
{
    /// <summary>
    /// The unique string that identifies the Bundle where the item assignments are going to be replaced.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string BundleSid { get; init; }

    /// <summary>
    /// The source bundle sid to copy the item assignments from.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string FromBundleSid { get; init; }
}
