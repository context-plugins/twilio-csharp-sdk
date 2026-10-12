using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1FlexFlowApi;

/// <summary>
/// The inputs of the FetchFlexFlow operation.
/// </summary>
public sealed record FetchFlexFlowRequest
{
    /// <summary>
    /// The SID of the Flex Flow resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FO[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
