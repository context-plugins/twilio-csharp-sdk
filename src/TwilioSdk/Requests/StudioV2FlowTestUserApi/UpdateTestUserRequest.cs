using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.StudioV2FlowTestUserApi;

/// <summary>
/// The inputs of the UpdateTestUser operation.
/// </summary>
public sealed record UpdateTestUserRequest
{
    /// <summary>
    /// Unique identifier of the flow.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FW[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// List of test user identities that can test draft versions of the flow.
    /// </summary>
    public required IReadOnlyList<string> TestUsers { get; init; }
}
