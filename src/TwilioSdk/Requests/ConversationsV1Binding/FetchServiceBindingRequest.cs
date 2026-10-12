using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1Binding;

/// <summary>
/// The inputs of the FetchServiceBinding operation.
/// </summary>
public sealed record FetchServiceBindingRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> the Binding resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// A 34 character string that uniquely identifies this resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BS[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
