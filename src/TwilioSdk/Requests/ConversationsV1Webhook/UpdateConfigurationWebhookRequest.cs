using System.Collections.Generic;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.ConversationsV1Webhook;

/// <summary>
/// The inputs of the UpdateConfigurationWebhook operation.
/// </summary>
public sealed record UpdateConfigurationWebhookRequest
{
    /// <summary>
    /// The HTTP method to be used when sending a webhook request.
    /// </summary>
    public string? Method { get; init; }

    /// <summary>
    /// The list of webhook event triggers that are enabled for this Service: <c>onMessageAdded</c>, <c>onMessageUpdated</c>, <c>onMessageRemoved</c>, <c>onMessageAdd</c>, <c>onMessageUpdate</c>, <c>onMessageRemove</c>, <c>onConversationUpdated</c>, <c>onConversationRemoved</c>, <c>onConversationAdd</c>, <c>onConversationAdded</c>, <c>onConversationRemove</c>, <c>onConversationUpdate</c>, <c>onConversationStateUpdated</c>, <c>onParticipantAdded</c>, <c>onParticipantUpdated</c>, <c>onParticipantRemoved</c>, <c>onParticipantAdd</c>, <c>onParticipantRemove</c>, <c>onParticipantUpdate</c>, <c>onDeliveryUpdated</c>, <c>onUserAdded</c>, <c>onUserUpdate</c>, <c>onUserUpdated</c>
    /// </summary>
    public IReadOnlyList<string>? Filters { get; init; }

    /// <summary>
    /// The absolute url the pre-event webhook request should be sent to.
    /// </summary>
    public string? PreWebhookUrl { get; init; }

    /// <summary>
    /// The absolute url the post-event webhook request should be sent to.
    /// </summary>
    public string? PostWebhookUrl { get; init; }

    /// <summary>
    /// The routing target of the webhook. Can be ordinary or route internally to Flex
    /// </summary>
    public ConfigurationWebhookEnumTarget? Target { get; init; }
}
