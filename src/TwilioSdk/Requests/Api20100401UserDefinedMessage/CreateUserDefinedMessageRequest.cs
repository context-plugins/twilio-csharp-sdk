using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401UserDefinedMessage;

/// <summary>
/// The inputs of the CreateUserDefinedMessage operation.
/// </summary>
public sealed record CreateUserDefinedMessageRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created User Defined Message.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/voice/api/call-resource">Call</see> the User Defined Message is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string CallSid { get; init; }

    /// <summary>
    /// The User Defined Message in the form of URL-encoded JSON string.
    /// </summary>
    public required string Content { get; init; }

    /// <summary>
    /// A unique string value to identify API call. This should be a unique string value per API call and can be a randomly generated.
    /// </summary>
    public string? IdempotencyKey { get; init; }
}
