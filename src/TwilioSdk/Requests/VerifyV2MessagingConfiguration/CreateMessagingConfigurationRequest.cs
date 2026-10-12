using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VerifyV2MessagingConfiguration;

/// <summary>
/// The inputs of the CreateMessagingConfiguration operation.
/// </summary>
public sealed record CreateMessagingConfigurationRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/verify/api/service">Service</see> that the resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VA[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The <see href="https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2">ISO-3166-1</see> country code of the country this configuration will be applied to. If this is a global configuration, Country will take the value <c>all</c>.
    /// </summary>
    public required string Country { get; init; }

    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/messaging/api/service-resource">Messaging Service</see> to be used to send SMS to the country of this configuration.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string MessagingServiceSid { get; init; }
}
