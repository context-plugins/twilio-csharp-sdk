using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1Binding;

/// <summary>
/// The inputs of the DeleteServiceBinding operation.
/// </summary>
public sealed record DeleteServiceBindingRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> to delete the Binding resource from.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// The SID of the Binding resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BS[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
