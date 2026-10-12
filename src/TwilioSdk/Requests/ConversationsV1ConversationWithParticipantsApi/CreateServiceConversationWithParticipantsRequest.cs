using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.ConversationsV1ConversationWithParticipantsApi;

/// <summary>
/// The inputs of the CreateServiceConversationWithParticipants operation.
/// </summary>
public sealed record CreateServiceConversationWithParticipantsRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> the Conversation resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// The X-Twilio-Webhook-Enabled HTTP request header
    /// </summary>
    public Confirmation? XTwilioWebhookEnabled { get; init; }

    /// <summary>
    /// The human-readable name of this conversation, limited to 256 characters. Optional.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// An application-defined string that uniquely identifies the resource. It can be used to address the resource in place of the resource's <c>sid</c> in the URL.
    /// </summary>
    public string? UniqueName { get; init; }

    /// <summary>
    /// The date that this resource was created.
    /// </summary>
    public DateTimeOffset? DateCreated { get; init; }

    /// <summary>
    /// The date that this resource was last updated.
    /// </summary>
    public DateTimeOffset? DateUpdated { get; init; }

    /// <summary>
    /// The unique ID of the <see href="https://www.twilio.com/docs/messaging/api/service-resource">Messaging Service</see> this conversation belongs to.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public string? MessagingServiceSid { get; init; }

    /// <summary>
    /// An optional string metadata field you can use to store any data you wish. The string value must contain structurally valid JSON if specified.  <b>Note</b> that if the attributes are not set "{}" will be returned.
    /// </summary>
    public string? Attributes { get; init; }

    /// <summary>
    /// Current state of this conversation. Can be either <c>initializing</c>, <c>active</c>, <c>inactive</c> or <c>closed</c> and defaults to <c>active</c>
    /// </summary>
    public ServiceConversationWithParticipantsEnumState? State { get; init; }

    /// <summary>
    /// ISO8601 duration when conversation will be switched to <c>inactive</c> state. Minimum value for this timer is 1 minute.
    /// </summary>
    public string? TimersInactive { get; init; }

    /// <summary>
    /// ISO8601 duration when conversation will be switched to <c>closed</c> state. Minimum value for this timer is 10 minutes.
    /// </summary>
    public string? TimersClosed { get; init; }

    /// <summary>
    /// The default email address that will be used when sending outbound emails in this conversation.
    /// </summary>
    public string? BindingsEmailAddress { get; init; }

    /// <summary>
    /// The default name that will be used when sending outbound emails in this conversation.
    /// </summary>
    public string? BindingsEmailName { get; init; }

    /// <summary>
    /// The participant to be added to the conversation in JSON format. The JSON object attributes are as parameters in <see href="https://www.twilio.com/docs/conversations/api/conversation-participant-resource">Participant Resource</see>. The maximum number of participants that can be added in a single request is 10.
    /// </summary>
    public IReadOnlyList<string>? Participant { get; init; }
}
