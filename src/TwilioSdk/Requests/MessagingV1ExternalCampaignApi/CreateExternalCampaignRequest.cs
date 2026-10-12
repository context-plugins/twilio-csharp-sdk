using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1ExternalCampaignApi;

/// <summary>
/// The inputs of the CreateExternalCampaign operation.
/// </summary>
public sealed record CreateExternalCampaignRequest
{
    /// <summary>
    /// ID of the preregistered campaign.
    /// </summary>
    public required string CampaignId { get; init; }

    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/messaging/api/service-resource">Messaging Service</see> that the resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string MessagingServiceSid { get; init; }

    /// <summary>
    /// Customers should use this flag during the ERC registration process to indicate to Twilio that the campaign being registered is undergoing CNP migration. It is important for the user to first trigger the CNP migration process for said campaign in their CSP portal and have Twilio accept the sharing request, before making this api call.
    /// </summary>
    public bool? CnpMigration { get; init; }
}
