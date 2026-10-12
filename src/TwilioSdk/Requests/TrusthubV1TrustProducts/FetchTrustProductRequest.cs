using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TrusthubV1TrustProducts;

/// <summary>
/// The inputs of the FetchTrustProduct operation.
/// </summary>
public sealed record FetchTrustProductRequest
{
    /// <summary>
    /// The unique string that we created to identify the Trust Product resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
