using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1LinkshorteningMessagingServiceApi;

/// <summary>
/// The inputs of the CreateLinkshorteningMessagingService operation.
/// </summary>
public sealed record CreateLinkshorteningMessagingServiceRequest
{
    /// <summary>
    /// The domain SID to associate with a messaging service. With URL shortening enabled, links in messages sent with the associated messaging service will be shortened to the provided domain
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^DN[0-9a-fA-F]{32}$")]
    public required string DomainSid { get; init; }

    /// <summary>
    /// A messaging service SID to associate with a domain. With URL shortening enabled, links in messages sent with the provided messaging service will be shortened to the associated domain
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string MessagingServiceSid { get; init; }
}
