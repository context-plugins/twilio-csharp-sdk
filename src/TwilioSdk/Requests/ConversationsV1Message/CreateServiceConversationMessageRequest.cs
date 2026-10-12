using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.ConversationsV1Message;

/// <summary>
/// The inputs of the CreateServiceConversationMessage operation.
/// </summary>
public sealed record CreateServiceConversationMessageRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> the Participant resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// The unique ID of the <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation</see> for this message.
    /// </summary>
    public required string ConversationSid { get; init; }

    /// <summary>
    /// The X-Twilio-Webhook-Enabled HTTP request header
    /// </summary>
    public Confirmation? XTwilioWebhookEnabled { get; init; }

    /// <summary>
    /// The channel specific identifier of the message's author. Defaults to <c>system</c>.
    /// </summary>
    public string? Author { get; init; }

    /// <summary>
    /// The content of the message, can be up to 1,600 characters long.
    /// </summary>
    public string? Body { get; init; }

    /// <summary>
    /// The date that this resource was created.
    /// </summary>
    public DateTimeOffset? DateCreated { get; init; }

    /// <summary>
    /// The date that this resource was last updated. <c>null</c> if the message has not been edited.
    /// </summary>
    public DateTimeOffset? DateUpdated { get; init; }

    /// <summary>
    /// A string metadata field you can use to store any data you wish. The string value must contain structurally valid JSON if specified.  <b>Note</b> that if the attributes are not set "{}" will be returned.
    /// </summary>
    public string? Attributes { get; init; }

    /// <summary>
    /// The Media SID to be attached to the new Message.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^ME[0-9a-fA-F]{32}$")]
    public string? MediaSid { get; init; }

    /// <summary>
    /// The unique ID of the multi-channel <see href="https://www.twilio.com/docs/content">Rich Content</see> template, required for template-generated messages.  <b>Note</b> that if this field is set, <c>Body</c> and <c>MediaSid</c> parameters are ignored.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^HX[0-9a-fA-F]{32}$")]
    public string? ContentSid { get; init; }

    /// <summary>
    /// A structurally valid JSON string that contains values to resolve Rich Content template variables.
    /// </summary>
    public string? ContentVariables { get; init; }

    /// <summary>
    /// The subject of the message, can be up to 256 characters long.
    /// </summary>
    public string? Subject { get; init; }
}
