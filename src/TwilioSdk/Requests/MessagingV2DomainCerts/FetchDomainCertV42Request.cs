using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV2DomainCerts;

/// <summary>
/// The inputs of the FetchDomainCertV42 operation.
/// </summary>
public sealed record FetchDomainCertV42Request
{
    /// <summary>
    /// Unique string used to identify the domain that this certificate should be associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^DN[0-9a-fA-F]{32}$")]
    public required string DomainSid { get; init; }
}
