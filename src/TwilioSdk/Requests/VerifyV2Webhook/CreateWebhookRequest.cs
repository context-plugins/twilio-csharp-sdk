using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.VerifyV2Webhook;

/// <summary>
/// The inputs of the CreateWebhook operation.
/// </summary>
public sealed record CreateWebhookRequest
{
    /// <summary>
    /// The unique SID identifier of the Service.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VA[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The string that you assigned to describe the webhook. <b>This value should not contain PII.</b>
    /// </summary>
    public required string FriendlyName { get; init; }

    /// <summary>
    /// The array of events that this Webhook is subscribed to. Possible event types: <c>*, factor.deleted, factor.created, factor.verified, challenge.approved, challenge.denied</c>
    /// </summary>
    public required IReadOnlyList<string> EventTypes { get; init; }

    /// <summary>
    /// The URL associated with this Webhook.
    /// </summary>
    public required string WebhookUrl { get; init; }

    /// <summary>
    /// The webhook status. Default value is <c>enabled</c>. One of: <c>enabled</c> or <c>disabled</c>
    /// </summary>
    public WebhookEnumStatus? Status { get; init; }

    /// <summary>
    /// The webhook version. Default value is <c>v2</c> which includes all the latest fields. Version <c>v1</c> is legacy and may be removed in the future.
    /// </summary>
    public WebhookEnumVersion? Version { get; init; }
}
