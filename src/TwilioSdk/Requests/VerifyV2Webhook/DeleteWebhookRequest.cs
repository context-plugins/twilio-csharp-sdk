using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VerifyV2Webhook;

/// <summary>
/// The inputs of the DeleteWebhook operation.
/// </summary>
public sealed record DeleteWebhookRequest
{
    /// <summary>
    /// The unique SID identifier of the Service.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VA[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Webhook resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^YW[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
