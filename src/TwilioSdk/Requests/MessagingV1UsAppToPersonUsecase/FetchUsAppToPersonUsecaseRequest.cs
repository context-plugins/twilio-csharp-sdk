using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1UsAppToPersonUsecase;

/// <summary>
/// The inputs of the FetchUsAppToPersonUsecase operation.
/// </summary>
public sealed record FetchUsAppToPersonUsecaseRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/messaging/api/service-resource">Messaging Service</see> to fetch the resource from.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string MessagingServiceSid { get; init; }

    /// <summary>
    /// The unique string to identify the A2P brand.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BN[0-9a-fA-F]{32}$")]
    public string? BrandRegistrationSid { get; init; }
}
