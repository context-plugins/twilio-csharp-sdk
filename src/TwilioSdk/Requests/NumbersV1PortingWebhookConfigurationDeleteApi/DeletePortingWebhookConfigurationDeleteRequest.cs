using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.NumbersV1PortingWebhookConfigurationDeleteApi;

/// <summary>
/// The inputs of the DeletePortingWebhookConfigurationDelete operation.
/// </summary>
public sealed record DeletePortingWebhookConfigurationDeleteRequest
{
    /// <summary>
    /// The webhook type for the configuration to be delete. <c>PORT_IN</c>, <c>PORT_OUT</c>
    /// </summary>
    public required PortingWebhookConfigurationDeleteEnumWebhookType WebhookType { get; init; }
}
