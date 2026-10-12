using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.ConversationsV1Binding;

/// <summary>
/// The inputs of the ListServiceBinding operation.
/// </summary>
public sealed record ListServiceBindingRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> the Binding resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// The push technology used by the Binding resources to read.  Can be: <c>apn</c>, <c>gcm</c>, <c>fcm</c>, or <c>twilsock</c>.  See <see href="https://www.twilio.com/docs/chat/push-notification-configuration">push notification configuration</see> for more info.
    /// </summary>
    public IReadOnlyList<ServiceBindingEnumBindingType>? BindingType { get; init; }

    /// <summary>
    /// The identity of a <see href="https://www.twilio.com/docs/conversations/api/user-resource">Conversation User</see> this binding belongs to. See <see href="https://www.twilio.com/docs/conversations/create-tokens">access tokens</see> for more details.
    /// </summary>
    public IReadOnlyList<string>? Identity { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 100.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public long? PageSize { get; init; }

    /// <summary>
    /// The page index. This value is simply for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token. This is provided by the API.
    /// </summary>
    public string? PageToken { get; init; }
}
