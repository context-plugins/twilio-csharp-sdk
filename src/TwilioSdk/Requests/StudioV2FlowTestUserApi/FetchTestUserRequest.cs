using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.StudioV2FlowTestUserApi;

/// <summary>
/// The inputs of the FetchTestUser operation.
/// </summary>
public sealed record FetchTestUserRequest
{
    /// <summary>
    /// Unique identifier of the flow.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FW[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
