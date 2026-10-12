using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1ConfigurationApi;

/// <summary>
/// The inputs of the UpdateServiceConfiguration operation.
/// </summary>
public sealed record UpdateServiceConfigurationRequest
{
    /// <summary>
    /// The SID of the Service configuration resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// The conversation-level role assigned to a conversation creator when they join a new conversation. See <see href="https://www.twilio.com/docs/conversations/api/role-resource">Conversation Role</see> for more info about roles.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RL[0-9a-fA-F]{32}$")]
    public string? DefaultConversationCreatorRoleSid { get; init; }

    /// <summary>
    /// The conversation-level role assigned to users when they are added to a conversation. See <see href="https://www.twilio.com/docs/conversations/api/role-resource">Conversation Role</see> for more info about roles.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RL[0-9a-fA-F]{32}$")]
    public string? DefaultConversationRoleSid { get; init; }

    /// <summary>
    /// The service-level role assigned to users when they are added to the service. See <see href="https://www.twilio.com/docs/conversations/api/role-resource">Conversation Role</see> for more info about roles.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RL[0-9a-fA-F]{32}$")]
    public string? DefaultChatServiceRoleSid { get; init; }

    /// <summary>
    /// Whether the <see href="https://www.twilio.com/docs/conversations/reachability">Reachability Indicator</see> is enabled for this Conversations Service. The default is <c>false</c>.
    /// </summary>
    public bool? ReachabilityEnabled { get; init; }
}
