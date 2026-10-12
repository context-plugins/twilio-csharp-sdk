using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1FlexFlowApi;

/// <summary>
/// The inputs of the DeleteFlexFlow operation.
/// </summary>
public sealed record DeleteFlexFlowRequest
{
    /// <summary>
    /// The SID of the Flex Flow resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FO[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
