using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1RoleApi;

/// <summary>
/// The inputs of the UpdateServiceRole operation.
/// </summary>
public sealed record UpdateServiceRoleRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> to update the Role resource in.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// The SID of the Role resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RL[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// A permission that you grant to the role. Only one permission can be granted per parameter. To assign more than one permission, repeat this parameter for each permission value. Note that the update action replaces all previously assigned permissions with those defined in the update action. To remove a permission, do not include it in the subsequent update action. The values for this parameter depend on the role's <c>type</c>.
    /// </summary>
    public required IReadOnlyList<string> Permission { get; init; }
}
