using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1RoleApi;

/// <summary>
/// The inputs of the DeleteRole operation.
/// </summary>
public sealed record DeleteRoleRequest
{
    /// <summary>
    /// The SID of the Role resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RL[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
