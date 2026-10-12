using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.ConversationsV1Webhook;

/// <summary>
/// The inputs of the UpdateServiceWebhookConfiguration operation.
/// </summary>
public sealed record UpdateServiceWebhookConfigurationRequest
{
    /// <summary>
    /// The unique ID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> this conversation belongs to.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// The absolute url the pre-event webhook request should be sent to.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? PreWebhookUrl { get; init; }

    /// <summary>
    /// The absolute url the post-event webhook request should be sent to.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? PostWebhookUrl { get; init; }

    /// <summary>
    /// The list of events that your configured webhook targets will receive. Events not configured here will not fire. Possible values are <c>onParticipantAdd</c>, <c>onParticipantAdded</c>, <c>onDeliveryUpdated</c>, <c>onConversationUpdated</c>, <c>onConversationRemove</c>, <c>onParticipantRemove</c>, <c>onConversationUpdate</c>, <c>onMessageAdd</c>, <c>onMessageRemoved</c>, <c>onParticipantUpdated</c>, <c>onConversationAdded</c>, <c>onMessageAdded</c>, <c>onConversationAdd</c>, <c>onConversationRemoved</c>, <c>onParticipantUpdate</c>, <c>onMessageRemove</c>, <c>onMessageUpdated</c>, <c>onParticipantRemoved</c>, <c>onMessageUpdate</c> or <c>onConversationStateUpdated</c>.
    /// </summary>
    public IReadOnlyList<string>? Filters { get; init; }

    /// <summary>
    /// The HTTP method to be used when sending a webhook request. One of <c>GET</c> or <c>POST</c>.
    /// </summary>
    public string? Method { get; init; }
}
