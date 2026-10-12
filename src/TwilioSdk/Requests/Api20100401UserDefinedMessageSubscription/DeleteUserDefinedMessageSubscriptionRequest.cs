using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401UserDefinedMessageSubscription;

/// <summary>
/// The inputs of the DeleteUserDefinedMessageSubscription operation.
/// </summary>
public sealed record DeleteUserDefinedMessageSubscriptionRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that subscribed to the User Defined Messages.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/voice/api/call-resource">Call</see> the User Defined Message Subscription is associated with. This refers to the Call SID that is producing the User Defined Messages.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string CallSid { get; init; }

    /// <summary>
    /// The SID that uniquely identifies this User Defined Message Subscription.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^ZY[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
