using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1DomainValidateDns;

/// <summary>
/// The inputs of the FetchDomainDnsValidation operation.
/// </summary>
public sealed record FetchDomainDnsValidationRequest
{
    /// <summary>
    /// Unique string used to identify the domain.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^DN[0-9a-fA-F]{32}$")]
    public required string DomainSid { get; init; }
}
