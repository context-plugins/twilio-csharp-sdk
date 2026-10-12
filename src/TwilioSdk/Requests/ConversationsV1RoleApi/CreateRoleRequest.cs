using System.Collections.Generic;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.ConversationsV1RoleApi;

/// <summary>
/// The inputs of the CreateRole operation.
/// </summary>
public sealed record CreateRoleRequest
{
    /// <summary>
    /// A descriptive string that you create to describe the new resource. It can be up to 64 characters long.
    /// </summary>
    public required string FriendlyName { get; init; }

    /// <summary>
    /// The type of role. Can be: <c>conversation</c> for <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation</see> roles or <c>service</c> for <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> roles.
    /// </summary>
    public required RoleEnumRoleType Type { get; init; }

    /// <summary>
    /// A permission that you grant to the new role. Only one permission can be granted per parameter. To assign more than one permission, repeat this parameter for each permission value. The values for this parameter depend on the role's <c>type</c>.
    /// </summary>
    public required IReadOnlyList<string> Permission { get; init; }
}
