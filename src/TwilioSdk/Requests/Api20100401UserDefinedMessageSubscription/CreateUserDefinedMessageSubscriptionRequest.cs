using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401UserDefinedMessageSubscription;

/// <summary>
/// The inputs of the CreateUserDefinedMessageSubscription operation.
/// </summary>
public sealed record CreateUserDefinedMessageSubscriptionRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that subscribed to the User Defined Messages.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/voice/api/call-resource">Call</see> the User Defined Messages subscription is associated with. This refers to the Call SID that is producing the user defined messages.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string CallSid { get; init; }

    /// <summary>
    /// The URL we should call using the <c>method</c> to send user defined events to your application. URLs must contain a valid hostname (underscores are not permitted).
    /// </summary>
    [Format(FormatKind.Uri)]
    public required string Callback { get; init; }

    /// <summary>
    /// A unique string value to identify API call. This should be a unique string value per API call and can be a randomly generated.
    /// </summary>
    public string? IdempotencyKey { get; init; }

    /// <summary>
    /// The HTTP method Twilio will use when requesting the above <c>Url</c>. Either <c>GET</c> or <c>POST</c>. Default is <c>POST</c>.
    /// </summary>
    public Method3? Method { get; init; }
}
