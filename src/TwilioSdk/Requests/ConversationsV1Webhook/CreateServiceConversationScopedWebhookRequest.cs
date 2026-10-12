using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.ConversationsV1Webhook;

/// <summary>
/// The inputs of the CreateServiceConversationScopedWebhook operation.
/// </summary>
public sealed record CreateServiceConversationScopedWebhookRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> the Participant resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// The unique ID of the <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation</see> for this webhook.
    /// </summary>
    public required string ConversationSid { get; init; }

    /// <summary>
    /// The target of this webhook: <c>webhook</c>, <c>studio</c>, <c>trigger</c>
    /// </summary>
    public required ServiceConversationScopedWebhookEnumTarget Target { get; init; }

    /// <summary>
    /// The absolute url the webhook request should be sent to.
    /// </summary>
    public string? ConfigurationUrl { get; init; }

    public ServiceConversationScopedWebhookEnumMethod? ConfigurationMethod { get; init; }

    /// <summary>
    /// The list of events, firing webhook event for this Conversation.
    /// </summary>
    public IReadOnlyList<string>? ConfigurationFilters { get; init; }

    /// <summary>
    /// The list of keywords, firing webhook event for this Conversation.
    /// </summary>
    public IReadOnlyList<string>? ConfigurationTriggers { get; init; }

    /// <summary>
    /// The studio flow SID, where the webhook should be sent to.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FW[0-9a-fA-F]{32}$")]
    public string? ConfigurationFlowSid { get; init; }

    /// <summary>
    /// The message index for which and it's successors the webhook will be replayed. Not set by default
    /// </summary>
    public int? ConfigurationReplayAfter { get; init; }
}
