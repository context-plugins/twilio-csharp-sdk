using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1LinkshorteningMessagingServiceDomainAssociationApi;

/// <summary>
/// The inputs of the FetchLinkshorteningMessagingServiceDomainAssociation operation.
/// </summary>
public sealed record FetchLinkshorteningMessagingServiceDomainAssociationRequest
{
    /// <summary>
    /// Unique string used to identify the Messaging service that this domain should be associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string MessagingServiceSid { get; init; }
}
