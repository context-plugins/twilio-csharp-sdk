using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1DomainCerts;

/// <summary>
/// The inputs of the UpdateDomainCertV4 operation.
/// </summary>
public sealed record UpdateDomainCertV4Request
{
    /// <summary>
    /// Unique string used to identify the domain that this certificate should be associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^DN[0-9a-fA-F]{32}$")]
    public required string DomainSid { get; init; }

    /// <summary>
    /// Contains the full TLS certificate and private for this domain in PEM format: https://en.wikipedia.org/wiki/Privacy-Enhanced_Mail. Twilio uses this information to process HTTPS traffic sent to your domain.
    /// </summary>
    public required string TlsCert { get; init; }
}
