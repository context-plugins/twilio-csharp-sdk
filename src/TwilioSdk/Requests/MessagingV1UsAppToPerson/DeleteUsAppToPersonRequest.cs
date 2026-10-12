using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1UsAppToPerson;

/// <summary>
/// The inputs of the DeleteUsAppToPerson operation.
/// </summary>
public sealed record DeleteUsAppToPersonRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/messaging/api/service-resource">Messaging Service</see> to delete the resource from.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string MessagingServiceSid { get; init; }

    /// <summary>
    /// The SID of the US A2P Compliance resource to delete <c>QE2c6890da8086d771620e9b13fadeba0b</c>.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^QE[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
