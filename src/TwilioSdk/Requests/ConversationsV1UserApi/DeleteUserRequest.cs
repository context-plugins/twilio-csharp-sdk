using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.ConversationsV1UserApi;

/// <summary>
/// The inputs of the DeleteUser operation.
/// </summary>
public sealed record DeleteUserRequest
{
    /// <summary>
    /// The SID of the User resource to delete. This value can be either the <c>sid</c> or the <c>identity</c> of the User resource to delete.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// The X-Twilio-Webhook-Enabled HTTP request header
    /// </summary>
    public Confirmation? XTwilioWebhookEnabled { get; init; }
}
