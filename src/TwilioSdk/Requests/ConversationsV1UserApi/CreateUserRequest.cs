using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.ConversationsV1UserApi;

/// <summary>
/// The inputs of the CreateUser operation.
/// </summary>
public sealed record CreateUserRequest
{
    /// <summary>
    /// The X-Twilio-Webhook-Enabled HTTP request header
    /// </summary>
    public Confirmation? XTwilioWebhookEnabled { get; init; }

    /// <summary>
    /// The application-defined string that uniquely identifies the resource's User within the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see>. This value is often a username or an email address, and is case-sensitive.
    /// </summary>
    public required string Identity { get; init; }

    /// <summary>
    /// The string that you assigned to describe the resource.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The JSON Object string that stores application-specific data. If attributes have not been set, <c>{}</c> is returned.
    /// </summary>
    public string? Attributes { get; init; }

    /// <summary>
    /// The SID of a service-level <see href="https://www.twilio.com/docs/conversations/api/role-resource">Role</see> to assign to the user.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RL[0-9a-fA-F]{32}$")]
    public string? RoleSid { get; init; }
}
