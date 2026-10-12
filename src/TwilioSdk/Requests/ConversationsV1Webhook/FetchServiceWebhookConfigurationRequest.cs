using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1Webhook;

/// <summary>
/// The inputs of the FetchServiceWebhookConfiguration operation.
/// </summary>
public sealed record FetchServiceWebhookConfigurationRequest
{
    /// <summary>
    /// The unique ID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> this conversation belongs to.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }
}
