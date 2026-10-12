using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV2ItemAssignment;

/// <summary>
/// The inputs of the DeleteItemAssignment operation.
/// </summary>
public sealed record DeleteItemAssignmentRequest
{
    /// <summary>
    /// The unique string that we created to identify the Bundle resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string BundleSid { get; init; }

    /// <summary>
    /// The unique string that we created to identify the Identity resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BV[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
