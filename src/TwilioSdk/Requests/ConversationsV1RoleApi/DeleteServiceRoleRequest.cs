using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1RoleApi;

/// <summary>
/// The inputs of the DeleteServiceRole operation.
/// </summary>
public sealed record DeleteServiceRoleRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> to delete the Role resource from.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// The SID of the Role resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RL[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
