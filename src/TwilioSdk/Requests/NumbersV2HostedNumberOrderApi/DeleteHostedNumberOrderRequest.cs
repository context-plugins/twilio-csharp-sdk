using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV2HostedNumberOrderApi;

/// <summary>
/// The inputs of the DeleteHostedNumberOrder operation.
/// </summary>
public sealed record DeleteHostedNumberOrderRequest
{
    /// <summary>
    /// A 34 character string that uniquely identifies this HostedNumberOrder.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^HR[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
